
/* WARNING: Possible PIC construction at 0x000180588410: Changing call to branch */
/* WARNING: Possible PIC construction at 0x000180588452: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x000180588415) */
/* WARNING: Removing unreachable block (ram,0x000180588457) */

void FUN_180588330(longlong *param_1,uint *param_2,char *param_3)

{
  undefined8 *puVar1;
  longlong lVar2;
  uint uVar3;
  char *pcVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  longlong lStackX_10;
  
  puVar1 = (undefined8 *)*param_1;
  uVar6 = (ulonglong)(int)((*param_3 != '\0') + 3);
  if (*param_2 <= uVar6) {
    lVar2 = puVar1[2];
    uVar6 = lVar2 + uVar6;
    if ((ulonglong)puVar1[3] < uVar6) {
      (**(code **)*puVar1)(puVar1,uVar6);
    }
    puVar1[2] = uVar6;
    pcVar4 = (char *)(lVar2 + puVar1[1]);
    if (*param_3 != '\0') {
      *pcVar4 = *param_3;
      pcVar4 = pcVar4 + 1;
    }
                    /* WARNING: Could not recover jumptable at 0x0001805883b3. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    memmove(pcVar4,*(undefined8 *)(param_3 + 8),3);
    return;
  }
  uVar5 = *param_2 - uVar6;
  lVar2 = puVar1[2];
  uVar6 = uVar5 + lVar2 + uVar6;
  if ((ulonglong)puVar1[3] < uVar6) {
    (**(code **)*puVar1)(puVar1,uVar6);
  }
  puVar1[2] = uVar6;
  uVar3 = param_2[1];
  lStackX_10 = puVar1[1] + lVar2;
  if (param_2[2] != 2) {
    if (param_2[2] == 3) {
      uVar5 = uVar5 >> 1;
    }
    else {
      FUN_180589030(param_3,&lStackX_10);
    }
  }
                    /* WARNING: Could not recover jumptable at 0x000180746610. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  memset(lStackX_10,(int)(char)uVar3,uVar5);
  return;
}

