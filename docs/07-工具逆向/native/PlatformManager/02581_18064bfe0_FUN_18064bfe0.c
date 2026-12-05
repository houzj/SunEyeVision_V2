
undefined8 * FUN_18064bfe0(undefined8 *param_1,undefined8 *param_2,undefined2 param_3)

{
  ulonglong uVar1;
  longlong lVar2;
  undefined8 *puVar3;
  undefined2 auStackX_20 [4];
  undefined *puStack_68;
  undefined8 uStack_60;
  undefined *apuStack_58 [3];
  undefined *apuStack_40 [3];
  
  uStack_60 = 0xfffffffffffffffe;
  lVar2 = param_1[2];
  if (lVar2 == 0) {
    puVar3 = (undefined8 *)*param_1;
  }
  else {
    if ((*(char *)(lVar2 + 0x11) == '\0') || (*(char *)(lVar2 + 0x11) == 'c')) {
      if ((*(int *)(lVar2 + 8) == 4) || (*(char *)(lVar2 + 0x10) != '\0')) {
        puStack_68 = &UNK_1807ca208;
        __0exception_std__QEAA_AEBQEBD_Z(apuStack_58,&puStack_68);
        apuStack_58[0] = &UNK_1807c9090;
        __0exception_std__QEAA_AEBV01__Z(apuStack_40,apuStack_58);
        apuStack_40[0] = &UNK_1807c9090;
        func_0x0001807464e2(apuStack_40,&UNK_18084e0d0);
        __1exception_std__UEAA_XZ(apuStack_58);
      }
      if (param_1[2] != 0) {
        auStackX_20[0] = param_3;
        FUN_18064e300(param_1,param_1[2],auStackX_20);
        goto code_r0x00018064c107;
      }
    }
    else if (lVar2 != 0) {
      FUN_18064c9c0(param_1,param_3,lVar2);
      goto code_r0x00018064c107;
    }
    puVar3 = (undefined8 *)*param_1;
  }
  lVar2 = puVar3[2];
  uVar1 = lVar2 + 1;
  if ((ulonglong)puVar3[3] < uVar1) {
    (**(code **)*puVar3)(puVar3,uVar1);
  }
  puVar3[2] = uVar1;
  *(undefined2 *)(puVar3[1] + lVar2 * 2) = param_3;
code_r0x00018064c107:
  *param_2 = *param_1;
  return param_2;
}

