
longlong FUN_1806fa260(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  longlong *plVar2;
  undefined8 uVar3;
  undefined8 *puStack_50;
  int iStack_48;
  undefined8 uStack_40;
  undefined1 auStack_38 [48];
  
  uVar3 = 0xfffffffffffffffe;
  iStack_48 = 0;
  FUN_1806fa900(&puStack_50);
  uStack_40 = 0;
  plVar2 = (longlong *)FUN_1806ffeb0(param_1,auStack_38,&puStack_50,param_4,uVar3);
  lVar1 = *plVar2;
  if ((iStack_48 == 9) && (puStack_50 != (undefined8 *)0x0)) {
    if (0xf < (ulonglong)puStack_50[3]) {
      func_0x000180745cac(*puStack_50);
    }
    puStack_50[3] = 0xf;
    puStack_50[2] = 0;
    *(undefined1 *)puStack_50 = 0;
    func_0x000180745cac(puStack_50);
  }
  return lVar1 + 0x10;
}

