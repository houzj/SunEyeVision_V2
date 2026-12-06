
void FUN_1801575f0(longlong param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  undefined1 local_30 [8];
  undefined8 local_28;
  longlong local_20;
  longlong local_18;
  
  FUN_180158cf0(local_30,10,param_1 + 8,param_4,0xfffffffffffffffe);
  lVar1 = *(longlong *)(param_2 + 0x18) +
          SUB168(SEXT816(-0x29406b2a1a85bd43) * SEXT816(*(longlong *)(param_2 + 0x18)),8);
  FUN_180157530((lVar1 >> 0x17) - (lVar1 >> 0x3f),param_4);
  if ((local_20 != 0) && (local_18 != 0)) {
    FUN_180159fb0(local_28,local_18,local_18 + local_20);
  }
  return;
}

