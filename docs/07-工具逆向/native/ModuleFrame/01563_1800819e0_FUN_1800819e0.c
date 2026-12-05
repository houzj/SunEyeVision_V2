
void FUN_1800819e0(longlong param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  longlong lVar2;
  void *pvVar3;
  ulonglong uVar4;
  
  if ((((char)*(longlong *)(param_1 + 0x20) + *(char *)(param_1 + 0x18) & 1U) == 0) &&
     (*(ulonglong *)(param_1 + 0x10) <= *(longlong *)(param_1 + 0x20) + 2U >> 1)) {
    FUN_180081e30(param_1);
  }
  *(ulonglong *)(param_1 + 0x18) =
       *(ulonglong *)(param_1 + 0x18) & *(longlong *)(param_1 + 0x10) * 2 - 1U;
  uVar4 = *(longlong *)(param_1 + 0x18) + *(longlong *)(param_1 + 0x20);
  lVar2 = (*(longlong *)(param_1 + 0x10) - 1U & uVar4 >> 1) * 8;
  if (*(longlong *)(lVar2 + *(longlong *)(param_1 + 8)) == 0) {
    pvVar3 = operator_new(0x10);
    if (pvVar3 == (void *)0x0) {
                    /* WARNING: Subroutine does not return */
      std::_Xbad_alloc();
    }
    *(void **)(lVar2 + *(longlong *)(param_1 + 8)) = pvVar3;
  }
  puVar1 = (undefined8 *)
           (*(longlong *)(*(longlong *)(param_1 + 8) + lVar2) + (ulonglong)((uint)uVar4 & 1) * 8);
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = *param_2;
  }
  *(longlong *)(param_1 + 0x20) = *(longlong *)(param_1 + 0x20) + 1;
  return;
}

