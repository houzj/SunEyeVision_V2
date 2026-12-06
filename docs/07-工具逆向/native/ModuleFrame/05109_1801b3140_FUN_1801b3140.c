
undefined1 FUN_1801b3140(longlong param_1,undefined8 param_2,undefined4 param_3,undefined8 param_4)

{
  longlong *plVar1;
  undefined1 uVar2;
  undefined1 local_18 [16];
  
  plVar1 = (longlong *)FUN_1801b2f70(param_1 + 8,local_18,param_2,param_3);
  if (*plVar1 == 0) {
    return 0;
  }
  uVar2 = FUN_1801a47e0(param_4,*plVar1,plVar1[1] & 0xffffffff);
  return uVar2;
}

