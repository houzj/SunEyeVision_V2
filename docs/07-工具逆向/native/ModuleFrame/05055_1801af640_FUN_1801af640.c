
char * FUN_1801af640(longlong param_1,longlong param_2)

{
  longlong lVar1;
  char *pcVar2;
  char *pcVar3;
  longlong lVar4;
  
  *(undefined1 *)(param_2 + 0x15) = 0;
  pcVar2 = (char *)(param_2 + 0x14);
  if (-1 < param_1) {
    do {
      pcVar3 = pcVar2;
      lVar4 = param_1 / 10;
      *pcVar3 = (char)param_1 + (char)lVar4 * -10 + '0';
      pcVar2 = pcVar3 + -1;
      param_1 = lVar4;
    } while (0 < lVar4);
    return pcVar3;
  }
  if (param_1 < -9) {
    lVar4 = (-10 - param_1) / 10;
    *pcVar2 = (char)(-10 - param_1) + (char)lVar4 * -10 + '0';
    pcVar2 = (char *)(param_2 + 0x13);
    lVar4 = lVar4 + 1;
    do {
      pcVar3 = pcVar2 + -1;
      lVar1 = lVar4 / 10;
      *pcVar2 = (char)lVar4 + (char)lVar1 * -10 + '0';
      pcVar2 = pcVar3;
      lVar4 = lVar1;
    } while (0 < lVar1);
    *pcVar3 = '-';
    return pcVar3;
  }
  *pcVar2 = '0' - (char)param_1;
  *(undefined1 *)(param_2 + 0x13) = 0x2d;
  return (char *)(param_2 + 0x13);
}

