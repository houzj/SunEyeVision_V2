
char * FUN_1801af530(int param_1,longlong param_2)

{
  int iVar1;
  char *pcVar2;
  char *pcVar3;
  int iVar4;
  
  *(undefined1 *)(param_2 + 0xb) = 0;
  pcVar2 = (char *)(param_2 + 10);
  if (-1 < param_1) {
    do {
      pcVar3 = pcVar2;
      iVar4 = param_1 / 10;
      *pcVar3 = (char)param_1 + (char)iVar4 * -10 + '0';
      pcVar2 = pcVar3 + -1;
      param_1 = iVar4;
    } while (0 < iVar4);
    return pcVar3;
  }
  if (param_1 < -9) {
    iVar4 = (-10 - param_1) / 10;
    *pcVar2 = (char)(-10 - param_1) + (char)iVar4 * -10 + '0';
    pcVar2 = (char *)(param_2 + 9);
    iVar4 = iVar4 + 1;
    do {
      pcVar3 = pcVar2 + -1;
      iVar1 = iVar4 / 10;
      *pcVar2 = (char)iVar4 + (char)iVar1 * -10 + '0';
      pcVar2 = pcVar3;
      iVar4 = iVar1;
    } while (0 < iVar1);
    *pcVar3 = '-';
    return pcVar3;
  }
  *pcVar2 = '0' - (char)param_1;
  *(undefined1 *)(param_2 + 9) = 0x2d;
  return (char *)(param_2 + 9);
}

