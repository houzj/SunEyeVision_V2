
char * FUN_1806a81b0(char *param_1,ulonglong param_2,char param_3)

{
  code *pcVar1;
  char *pcVar2;
  
  if (param_2 == 0xffffffffffffffff) {
    __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
    pcVar1 = (code *)swi(3);
    pcVar2 = (char *)(*pcVar1)();
    return pcVar2;
  }
  if (param_2 != 0xffffffffffffffff) {
    if (*(ulonglong *)(param_1 + 0x18) < param_2) {
      FUN_180578230(param_1,param_2,*(undefined8 *)(param_1 + 0x10));
    }
    else if (param_2 == 0) {
      param_1[0x10] = '\0';
      param_1[0x11] = '\0';
      param_1[0x12] = '\0';
      param_1[0x13] = '\0';
      param_1[0x14] = '\0';
      param_1[0x15] = '\0';
      param_1[0x16] = '\0';
      param_1[0x17] = '\0';
      if (*(ulonglong *)(param_1 + 0x18) < 0x10) {
        *param_1 = '\0';
        return param_1;
      }
      **(undefined1 **)param_1 = 0;
      return param_1;
    }
    if (param_2 != 0) {
      if (param_2 == 1) {
        if (*(ulonglong *)(param_1 + 0x18) < 0x10) {
          *param_1 = param_3;
        }
        else {
          **(char **)param_1 = param_3;
        }
      }
      else {
        pcVar2 = param_1;
        if (0xf < *(ulonglong *)(param_1 + 0x18)) {
          pcVar2 = *(char **)param_1;
        }
        func_0x000180746610(pcVar2,(int)param_3,param_2);
      }
      *(ulonglong *)(param_1 + 0x10) = param_2;
      pcVar2 = param_1;
      if (0xf < *(ulonglong *)(param_1 + 0x18)) {
        pcVar2 = *(char **)param_1;
      }
      pcVar2[param_2] = '\0';
    }
    return param_1;
  }
  __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
  pcVar1 = (code *)swi(3);
  pcVar2 = (char *)(*pcVar1)();
  return pcVar2;
}

