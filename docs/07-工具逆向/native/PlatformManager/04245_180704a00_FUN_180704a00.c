
undefined1 FUN_180704a00(longlong param_1,undefined8 param_2,undefined4 param_3,undefined8 param_4)

{
  longlong *plVar1;
  undefined1 uVar2;
  undefined1 auStack_18 [16];
  
  plVar1 = (longlong *)FUN_180704830(param_1 + 8,auStack_18,param_2,param_3);
  if (*plVar1 == 0) {
    return 0;
  }
  uVar2 = func_0x0001806f6060(param_4,*plVar1,plVar1[1] & 0xffffffff);
  return uVar2;
}

