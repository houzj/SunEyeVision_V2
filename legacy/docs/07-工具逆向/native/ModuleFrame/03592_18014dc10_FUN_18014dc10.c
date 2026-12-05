
void FUN_18014dc10(undefined8 *param_1,longlong *param_2)

{
  short *psVar1;
  short *psVar2;
  char *pcVar3;
  longlong lVar4;
  longlong lVar5;
  
  pcVar3 = (char *)*param_1;
  psVar2 = (short *)*param_2;
  lVar4 = 0;
  lVar5 = (longlong)(pcVar3 + param_1[1]) - (longlong)pcVar3;
  if (pcVar3 + param_1[1] < pcVar3) {
    lVar5 = lVar4;
  }
  psVar1 = psVar2;
  if (lVar5 != 0) {
    do {
      lVar4 = lVar4 + 1;
      psVar2 = psVar1 + 1;
      *psVar1 = (short)*pcVar3;
      pcVar3 = pcVar3 + 1;
      psVar1 = psVar2;
    } while (lVar4 != lVar5);
  }
  *param_2 = (longlong)psVar2;
  return;
}

