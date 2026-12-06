
/* WARNING: Possible PIC construction at 0x000180587f71: Changing call to branch */
/* WARNING: Possible PIC construction at 0x000180587fb3: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x000180587f76) */
/* WARNING: Removing unreachable block (ram,0x000180587fb8) */

void FUN_180587e80(longlong *param_1,uint *param_2,longlong *param_3)

{
  undefined8 *puVar1;
  longlong lVar2;
  uint uVar3;
  ulonglong uVar4;
  char *pcVar5;
  ulonglong uVar6;
  longlong lStackX_10;
  
  puVar1 = (undefined8 *)*param_1;
  uVar4 = *(longlong *)(param_3[2] + 0x10) + (ulonglong)((char)param_3[1] != '\0');
  if (*param_2 <= uVar4) {
    lVar2 = puVar1[2];
    uVar4 = lVar2 + uVar4;
    if ((ulonglong)puVar1[3] < uVar4) {
      (**(code **)*puVar1)(puVar1,uVar4);
    }
    puVar1[2] = uVar4;
    pcVar5 = (char *)(lVar2 + puVar1[1]);
    if ((char)param_3[1] != '\0') {
      *pcVar5 = (char)param_3[1];
      pcVar5 = pcVar5 + 1;
      *param_3 = *param_3 + -1;
    }
    lVar2 = *(longlong *)(param_3[2] + 8);
                    /* WARNING: Could not recover jumptable at 0x000180587f12. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    memmove(pcVar5,lVar2,(*(longlong *)(param_3[2] + 0x10) - lVar2) + lVar2);
    return;
  }
  uVar6 = *param_2 - uVar4;
  lVar2 = puVar1[2];
  uVar4 = uVar6 + lVar2 + uVar4;
  if ((ulonglong)puVar1[3] < uVar4) {
    (**(code **)*puVar1)(puVar1,uVar4);
  }
  puVar1[2] = uVar4;
  uVar3 = param_2[1];
  lStackX_10 = puVar1[1] + lVar2;
  if (param_2[2] != 2) {
    if (param_2[2] == 3) {
      uVar6 = uVar6 >> 1;
    }
    else {
      FUN_180588d10(param_3,&lStackX_10);
    }
  }
                    /* WARNING: Could not recover jumptable at 0x000180746610. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  memset(lStackX_10,(int)(char)uVar3,uVar6);
  return;
}

