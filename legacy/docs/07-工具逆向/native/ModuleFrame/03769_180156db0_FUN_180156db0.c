
void FUN_180156db0(longlong param_1,undefined8 param_2,longlong param_3,undefined8 param_4)

{
  int iVar1;
  undefined1 local_30 [8];
  undefined8 local_28;
  longlong local_20;
  longlong local_18;
  
  FUN_180158cf0(local_30,2,param_1 + 8,param_4,0xfffffffffffffffe);
  iVar1 = *(int *)(param_3 + 8);
  if (0xc < iVar1) {
    iVar1 = iVar1 + -0xc;
  }
  FUN_1801554e0(iVar1,param_4);
  if ((local_20 != 0) && (local_18 != 0)) {
    FUN_180159fb0(local_28,local_18,local_18 + local_20);
  }
  return;
}

