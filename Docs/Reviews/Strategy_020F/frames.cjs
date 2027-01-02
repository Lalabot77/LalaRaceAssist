// Identical service properties to those read by the C# fixture, over the corresponding 007C host inputs.
init();lane();
function frame(scene){
 const sample=published.shift();
 test(sample.scene,scene);
 test(Object.keys(sample.fields).filter(k=>k.startsWith('Fuel.Service.')).length,34);
 L(sample.fields);
}
frame('capacity');
test(show('Space.Label'),'SPACE 18.3 L');
test(show('Space.Value'),'OVER 1.7 L');
test(show('Delta.Litres'),'+20.6 L');
stall();frame('rise');boxValues('20.0 L','8.0 L','12.0 L','0.0 L');
test(show('Tank.WillAdd','Text',gauge),'32.0 L');
frame('gap');boxValues('20.0 L','8.0 L','—','—');
T({FuelLevel:21});frame('resume');boxValues('20.0 L','9.0 L','11.0 L','+1.0 L');
test(show('Delta.Row'),'SAVE');
T({FuelLevel:22,PitSvFuel:19});frame('edit');boxValues('19.0 L','10.0 L','—','—');
leave();frame('depart');test(show('Delta.Litres'),'—');test(show('Immediate','Visible'),true);
frame('fresh');test(show('Delta.Litres'),'−9.0 L');
frame('restart');test(show('Delta.Litres'),'—');test(show('Added.Litres'),'—');
test(published.length,0);
