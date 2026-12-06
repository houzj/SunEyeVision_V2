
void FUN_18063e590(longlong param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  undefined1 auStack_38 [8];
  undefined8 uStack_30;
  longlong lStack_28;
  longlong lStack_20;
  
  if (*(longlong *)(param_1 + 8) == 0) {
    lStack_20 = *(longlong *)(param_2 + 0x50);
    if (lStack_20 == 0) {
      return;
    }
    lStack_28 = *(longlong *)(param_2 + 0x58) + lStack_20;
    uStack_30 = param_4;
  }
  else {
    FUN_18063d0a0(auStack_38,*(undefined8 *)(param_2 + 0x58),(longlong *)(param_1 + 8),param_4,
                  0xfffffffffffffffe);
    lVar1 = *(longlong *)(param_2 + 0x50);
    if (lVar1 != 0) {
      FUN_180647f00(param_4,lVar1,*(longlong *)(param_2 + 0x58) + lVar1);
    }
    if (lStack_28 == 0) {
      return;
    }
    if (lStack_20 == 0) {
      return;
    }
    lStack_28 = lStack_20 + lStack_28;
  }
  FUN_180647f00(uStack_30,lStack_20,lStack_28);
  return;
}

