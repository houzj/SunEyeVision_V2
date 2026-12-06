
char * FUN_180586310(char *param_1,char *param_2,undefined8 *param_3)

{
  undefined4 uVar1;
  char *pcStackX_8;
  undefined8 *puStack_58;
  undefined *puStack_50;
  undefined8 uStack_48;
  undefined *apuStack_40 [3];
  undefined *apuStack_28 [4];
  
  uStack_48 = 0xfffffffffffffffe;
  pcStackX_8 = param_1;
  if ((byte)(*param_1 - 0x30U) < 10) {
    uVar1 = FUN_180585ea0(&pcStackX_8,param_2);
    *(undefined4 *)*param_3 = uVar1;
  }
  else if (*param_1 == '{') {
    pcStackX_8 = param_1 + 1;
    if (((pcStackX_8 == param_2) ||
        (puStack_58 = param_3, pcStackX_8 = (char *)FUN_180586df0(pcStackX_8,param_2,&puStack_58),
        pcStackX_8 == param_2)) || (*pcStackX_8 != '}')) {
      puStack_50 = &UNK_1807c9fd8;
      __0exception_std__QEAA_AEBQEBD_Z(apuStack_40,&puStack_50);
      apuStack_40[0] = &UNK_1807c9090;
      __0exception_std__QEAA_AEBV01__Z(apuStack_28,apuStack_40);
      apuStack_28[0] = &UNK_1807c9090;
      func_0x0001807464e2(apuStack_28,&UNK_18084e0d0);
      __1exception_std__UEAA_XZ(apuStack_40);
    }
    else {
      pcStackX_8 = pcStackX_8 + 1;
    }
  }
  return pcStackX_8;
}

