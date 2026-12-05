
void thunk_FUN_18011b570(longlong param_1,undefined4 *param_2)

{
  undefined4 *puVar1;
  longlong lVar2;
  void *pvVar3;
  ulonglong uVar4;
  
  if ((((char)*(longlong *)(param_1 + 0x20) + *(char *)(param_1 + 0x18) & 3U) == 0) &&
     (*(ulonglong *)(param_1 + 0x10) <= *(longlong *)(param_1 + 0x20) + 4U >> 2)) {
    FUN_18011b790(param_1);
  }
  *(ulonglong *)(param_1 + 0x18) =
       *(ulonglong *)(param_1 + 0x18) & *(longlong *)(param_1 + 0x10) * 4 - 1U;
  uVar4 = *(longlong *)(param_1 + 0x18) + *(longlong *)(param_1 + 0x20);
  lVar2 = (*(longlong *)(param_1 + 0x10) - 1U & uVar4 >> 2) * 8;
  if (*(longlong *)(lVar2 + *(longlong *)(param_1 + 8)) == 0) {
    pvVar3 = operator_new(0x10);
    if (pvVar3 == (void *)0x0) {
                    /* WARNING: Subroutine does not return */
      std::_Xbad_alloc();
    }
    *(void **)(lVar2 + *(longlong *)(param_1 + 8)) = pvVar3;
  }
  puVar1 = (undefined4 *)
           (*(longlong *)(*(longlong *)(param_1 + 8) + lVar2) + (ulonglong)((uint)uVar4 & 3) * 4);
  if (puVar1 != (undefined4 *)0x0) {
    *puVar1 = *param_2;
  }
  *(longlong *)(param_1 + 0x20) = *(longlong *)(param_1 + 0x20) + 1;
  return;
}

