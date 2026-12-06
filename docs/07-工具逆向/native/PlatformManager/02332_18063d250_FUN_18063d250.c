
void FUN_18063d250(longlong param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  longlong lVar2;
  undefined1 auStack_38 [8];
  undefined8 uStack_30;
  longlong lStack_28;
  longlong lStack_20;
  
  lVar2 = (longlong)*(int *)(param_2 + 0x10) * 0x10;
  if (*(longlong *)(param_1 + 8) == 0) {
    lStack_20 = *(longlong *)(lVar2 + 0x180857c40);
    if (lStack_20 == 0) {
      return;
    }
    lStack_28 = *(longlong *)(lVar2 + 0x180857c48) + lStack_20;
    uStack_30 = param_4;
  }
  else {
    FUN_18063d0a0(auStack_38,*(undefined8 *)(lVar2 + 0x180857c48),(longlong *)(param_1 + 8),param_4,
                  0xfffffffffffffffe);
    lVar1 = *(longlong *)(lVar2 + 0x180857c40);
    if (lVar1 != 0) {
      FUN_180647f00(param_4,lVar1,*(longlong *)(lVar2 + 0x180857c48) + lVar1);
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

