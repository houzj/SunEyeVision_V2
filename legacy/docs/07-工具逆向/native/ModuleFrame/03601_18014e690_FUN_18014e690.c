
void FUN_18014e690(char *param_1,longlong *param_2)

{
  short *psVar1;
  short *psVar2;
  longlong lVar3;
  char *pcVar4;
  longlong lVar5;
  
  if (*param_1 != '\0') {
    *(short *)*param_2 = (short)*param_1;
    *param_2 = *param_2 + 2;
  }
  pcVar4 = *(char **)(param_1 + 8);
  psVar2 = (short *)*param_2;
  lVar3 = 0;
  lVar5 = (longlong)(pcVar4 + 3) - (longlong)pcVar4;
  if (pcVar4 + 3 < pcVar4) {
    lVar5 = lVar3;
  }
  psVar1 = psVar2;
  if (lVar5 != 0) {
    do {
      lVar3 = lVar3 + 1;
      psVar2 = psVar1 + 1;
      *psVar1 = (short)*pcVar4;
      pcVar4 = pcVar4 + 1;
      psVar1 = psVar2;
    } while (lVar3 != lVar5);
  }
  *param_2 = (longlong)psVar2;
  return;
}

