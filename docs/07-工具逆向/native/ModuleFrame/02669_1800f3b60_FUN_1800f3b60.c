
void FUN_1800f3b60(longlong param_1,undefined8 param_2)

{
  longlong lVar1;
  void *pvVar2;
  ulonglong uVar3;
  
  if (*(ulonglong *)(param_1 + 0x10) <= *(longlong *)(param_1 + 0x20) + 1U) {
    FUN_1800f3cd0();
  }
  uVar3 = *(longlong *)(param_1 + 0x10) - 1;
  *(ulonglong *)(param_1 + 0x18) = *(ulonglong *)(param_1 + 0x18) & uVar3;
  lVar1 = (uVar3 & *(longlong *)(param_1 + 0x18) + *(longlong *)(param_1 + 0x20)) * 8;
  if (*(longlong *)(lVar1 + *(longlong *)(param_1 + 8)) == 0) {
    pvVar2 = operator_new(0x20);
    if (pvVar2 == (void *)0x0) {
                    /* WARNING: Subroutine does not return */
      std::_Xbad_alloc();
    }
    *(void **)(lVar1 + *(longlong *)(param_1 + 8)) = pvVar2;
  }
  lVar1 = *(longlong *)(lVar1 + *(longlong *)(param_1 + 8));
  if (lVar1 != 0) {
    *(undefined8 *)(lVar1 + 0x18) = 0;
    FUN_1800f3f70(lVar1,param_2);
  }
  *(longlong *)(param_1 + 0x20) = *(longlong *)(param_1 + 0x20) + 1;
  return;
}

