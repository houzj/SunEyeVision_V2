
undefined * Catch_All_1801ec280(undefined8 param_1,longlong param_2)

{
  longlong lVar1;
  void *pvVar2;
  ulonglong uVar3;
  
  lVar1 = *(longlong *)(param_2 + 0x68);
  *(longlong *)(param_2 + 0x68) = lVar1;
  pvVar2 = (void *)0x0;
  uVar3 = lVar1 + 1;
  if (uVar3 != 0) {
    if (uVar3 < 0x8000000000000000) {
      pvVar2 = operator_new(uVar3 * 2);
      if (pvVar2 != (void *)0x0) goto LAB_1801ec2bf;
    }
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
LAB_1801ec2bf:
  *(void **)(param_2 + 0x78) = pvVar2;
  return &DAT_18003f18d;
}

