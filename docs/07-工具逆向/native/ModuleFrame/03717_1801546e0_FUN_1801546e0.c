
undefined8 * FUN_1801546e0(undefined8 *param_1,undefined8 *param_2)

{
  int iVar1;
  longlong lVar2;
  undefined8 uVar3;
  bool bVar4;
  undefined **local_28 [4];
  
  *param_1 = 0;
  param_1[1] = 0;
  lVar2 = param_2[1];
  uVar3 = *param_2;
  if (lVar2 != 0) {
    iVar1 = *(int *)(lVar2 + 8);
    while (iVar1 != 0) {
      LOCK();
      bVar4 = iVar1 == *(int *)(lVar2 + 8);
      if (bVar4) {
        *(int *)(lVar2 + 8) = iVar1 + 1;
      }
      UNLOCK();
      if (bVar4) {
        FUN_180015c40(param_1,uVar3);
        return param_1;
      }
      iVar1 = *(int *)(lVar2 + 8);
    }
  }
  std::exception::exception((exception *)local_28);
  local_28[0] = std::bad_weak_ptr::vftable;
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_28,(ThrowInfo *)&DAT_1802a04a0);
}

