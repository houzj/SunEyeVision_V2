
char * FUN_18063a000(uint param_1,char *param_2)

{
  uint uVar1;
  uint uVar2;
  uint uVar3;
  char *pcVar4;
  char *pcVar5;
  uint uVar6;
  
  if (param_1 < 10000) {
    uVar6 = (param_1 / 100) * 2;
    uVar3 = (param_1 % 100) * 2;
    pcVar4 = param_2;
    if (999 < param_1) {
      pcVar4 = param_2 + 1;
      *param_2 = (&UNK_1807e38a0)[uVar6];
    }
    pcVar5 = pcVar4;
    if (99 < param_1) {
      pcVar5 = pcVar4 + 1;
      *pcVar4 = (&UNK_1807e38a0)[uVar6 + 1];
    }
    pcVar4 = pcVar5;
    if (9 < param_1) {
      pcVar4 = pcVar5 + 1;
      *pcVar5 = (&UNK_1807e38a0)[uVar3];
    }
    *pcVar4 = (&UNK_1807e38a0)[uVar3 + 1];
    return pcVar4 + 1;
  }
  if (param_1 < 100000000) {
    uVar1 = ((param_1 / 10000) / 100) * 2;
    uVar3 = ((param_1 / 10000) % 100) * 2;
    uVar2 = ((param_1 % 10000) / 100) * 2;
    uVar6 = ((param_1 % 10000) % 100) * 2;
    pcVar4 = param_2;
    if (9999999 < param_1) {
      pcVar4 = param_2 + 1;
      *param_2 = (&UNK_1807e38a0)[uVar1];
    }
    pcVar5 = pcVar4;
    if (999999 < param_1) {
      pcVar5 = pcVar4 + 1;
      *pcVar4 = (&UNK_1807e38a0)[uVar1 + 1];
    }
    pcVar4 = pcVar5;
    if (99999 < param_1) {
      pcVar4 = pcVar5 + 1;
      *pcVar5 = (&UNK_1807e38a0)[uVar3];
    }
    *pcVar4 = (&UNK_1807e38a0)[uVar3 + 1];
    pcVar4[1] = (&UNK_1807e38a0)[uVar2];
    pcVar4[2] = (&UNK_1807e38a0)[uVar2 + 1];
    pcVar4[3] = (&UNK_1807e38a0)[uVar6];
    pcVar4[4] = (&UNK_1807e38a0)[uVar6 + 1];
    return pcVar4 + 5;
  }
  uVar3 = (uint)((ulonglong)param_1 / 100000000);
  uVar6 = param_1 + uVar3 * -100000000;
  if (uVar3 < 10) {
    pcVar4 = param_2 + 1;
    *param_2 = (char)((ulonglong)param_1 / 100000000) + '0';
  }
  else {
    pcVar4 = param_2 + 2;
    *param_2 = (&UNK_1807e38a0)[uVar3 * 2];
    param_2[1] = (&UNK_1807e38a0)[uVar3 * 2 + 1];
  }
  uVar3 = uVar6 / 10000;
  uVar6 = uVar6 % 10000;
  uVar1 = (uVar3 / 100) * 2;
  uVar3 = (uVar3 % 100) * 2;
  uVar2 = (uVar6 / 100) * 2;
  *pcVar4 = (&UNK_1807e38a0)[uVar1];
  uVar6 = (uVar6 % 100) * 2;
  pcVar4[1] = (&UNK_1807e38a0)[uVar1 + 1];
  pcVar4[2] = (&UNK_1807e38a0)[uVar3];
  pcVar4[3] = (&UNK_1807e38a0)[uVar3 + 1];
  pcVar4[4] = (&UNK_1807e38a0)[uVar2];
  pcVar4[5] = (&UNK_1807e38a0)[uVar2 + 1];
  pcVar4[6] = (&UNK_1807e38a0)[uVar6];
  pcVar4[7] = (&UNK_1807e38a0)[uVar6 + 1];
  return pcVar4 + 8;
}

