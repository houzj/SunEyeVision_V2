
void FUN_1801571d0(longlong param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  longlong lVar2;
  undefined1 local_30 [8];
  undefined8 local_28;
  longlong local_20;
  longlong local_18;
  
  lVar2 = *(longlong *)(param_2 + 0x18);
  lVar1 = SUB168(SEXT816(-0x29406b2a1a85bd43) * SEXT816(lVar2),8) + lVar2;
  lVar2 = lVar2 / 10 + ((lVar1 >> 0x17) - (lVar1 >> 0x3f)) * -1000000;
  if (*(longlong *)(param_1 + 8) == 0) {
    FUN_180157390(lVar2,6,param_4,param_4,0xfffffffffffffffe);
  }
  else {
    FUN_180158cf0(local_30,6);
    FUN_180157390(lVar2,6,param_4);
    if ((local_20 != 0) && (local_18 != 0)) {
      FUN_180159fb0(local_28,local_18,local_18 + local_20);
    }
  }
  return;
}

