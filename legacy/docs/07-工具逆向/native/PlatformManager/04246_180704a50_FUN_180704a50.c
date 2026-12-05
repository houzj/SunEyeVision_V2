
undefined1 FUN_180704a50(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  longlong lVar2;
  undefined1 uVar3;
  undefined1 auStack_18 [16];
  
  plVar1 = (longlong *)FUN_180704aa0(param_1 + 8,auStack_18,param_2);
  lVar2 = *plVar1;
  if (lVar2 == 0) {
    return 0;
  }
  uVar3 = func_0x0001806f6060(param_3,lVar2,plVar1[1] & 0xffffffff,param_4,lVar2);
  return uVar3;
}

