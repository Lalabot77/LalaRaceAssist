"""Stopwatch spans in temporary sources. Some spans nest. Never sum these columns."""
def instrument(edit, earlier):
    columns = []

    def span(file, label, first, last=None):
        index = len(columns)
        columns.append(label)
        begin = f'long g{index}=Probe.Stamp(); '
        end = f' Meter.Span({index},g{index});'
        edit(file, first, begin+first+('' if last else end))
        if last:
            edit(file, last, last+end)

    store = 'EngineerStore'
    proof = 'EngineerContinuity'
    span(store, 'encode', 'byte[] bytes = Utf8.GetBytes(snapshot.Encode());')
    span(store, 'journal', 'Require(JournalMatches());')
    span(store, 'readback', 'Require(Hash(Bytes("")) == primary', 'Hash(Bytes(".tmp")) == temporary);')
    span(store, 'pending', 'Append(PendingTag + JsonConvert.SerializeObject(pending));')
    span(store, 'terminal', 'Append(Committed); Probe.Hit("local-C");')
    span(store, 'admission', 'using (var admission = admit?.Invoke(prepared))', 'Probe.Hit("admitted");')
    span(store, 'tempFlush', 'file.Flush(true); Probe.Hit("temp"+"-after");')
    # Start immediately before the actual flush, after the synthetic marker.
    span(store, 'lineFlush', 'file.Flush(true); Probe.Hit((value.StartsWith("P ")? "line-P": "line-"+value)+"-after");')
    span(proof, 'proofFlush', 'stream.Flush(true);')
    span(proof, 'proofCheck', 'var bytes = ProofBytes();\n            Hold = "Reconciliation required";',
         'Require(Hash(bytes) == _proofHash && (staging || ProofBytes(".next") == null));')
    span(proof, 'proofInstall', 'if (_proofHash == null) File.Move(stage, _proofPath);',
         'else File.Replace(stage, _proofPath, null);')
    span('EngineerSession', 'publish', 'lock (Sync)\n                    {\n                        if (preview != null) _committing = false;',
         'Meter.Finish(metric,committed);')
    # End this interval before the transaction is removed from the thread-local meter.
    edit('EngineerSession','Meter.Finish(metric,committed); Meter.Span(11,g11);',
         'Meter.Span(11,g11); Meter.Finish(metric,committed);')
    if not earlier:
        span(store, 'separation', 'if (Independent) Require(IsolatePrevious() == Previous);',
             'else Require(!HasIndependent());')
    # Only ordinary session Save constructs its snapshot here, before enqueue.
    edit('EngineerSession','var snapshot = Record.Snapshot();',
         'var tG=Probe.Stamp(); var snapshot = Record.Snapshot(); Meter.Copy=Probe.Ms(tG);')
    edit('Meter','bool committed;', '''bool committed;
    [ThreadStatic] internal static double Copy;
    double snapshotTime;
    double[] spans=new double[COUNT];
    internal static void Span(int n,long t) { if(active!=null) active.spans[n]+=Probe.Ms(t); }
'''.replace('COUNT',str(len(columns))))
    edit('Meter','Pending.Enqueue(m);','m.snapshotTime=Copy; Copy=0; Pending.Enqueue(m);')
    edit('Meter','latency,committed"', 'latency,committed,snapshot,'+','.join(columns)+'"')
    edit('Meter','{m.committed}"));','{m.committed},{m.snapshotTime:F5},'+
         ','.join('{m.spans['+str(i)+']:F5}' for i in range(len(columns)))+'"));')
    edit(store,'var doc = Decode(bytes, _key);','Meter.Payload(bytes.Length); var doc = Decode(bytes, _key);')
