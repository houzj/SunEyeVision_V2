
void FUN_18014e890(longlong *param_1,longlong *param_2)

{
  short *psVar1;
  short *psVar2;
  char *pcVar3;
  char *pcVar4;
  longlong lVar5;
  longlong lVar6;
  
  if ((char)param_1[1] != '\0') {
    *(short *)*param_2 = (short)(char)param_1[1];
    *param_2 = *param_2 + 2;
    *param_1 = *param_1 + -1;
  }
  lVar6 = param_1[2];
  psVar2 = (short *)*param_2;
  lVar5 = 0;
  pcVar4 = *(char **)(lVar6 + 8);
  pcVar3 = (char *)(*(longlong *)(lVar6 + 0x10) + *(longlong *)(lVar6 + 8));
  lVar6 = (longlong)pcVar3 - (longlong)pcVar4;
  if (pcVar3 < pcVar4) {
    lVar6 = lVar5;
  }
  psVar1 = psVar2;
  if (lVar6 != 0) {
    do {
      lVar5 = lVar5 + 1;
      psVar2 = psVar1 + 1;
      *psVar1 = (short)*pcVar4;
      pcVar4 = pcVar4 + 1;
      psVar1 = psVar2;
    } while (lVar5 != lVar6);
  }
  *param_2 = (longlong)psVar2;
  return;
}

