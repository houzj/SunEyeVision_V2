
void FUN_180586720(longlong *param_1,char param_2)

{
  ulonglong uVar1;
  uint uVar2;
  longlong lVar3;
  undefined8 *puVar4;
  ulonglong uVar5;
  char *pcVar6;
  char *pcStack_18;
  ulonglong uStack_10;
  
  pcVar6 = "false";
  if (param_2 != '\0') {
    pcVar6 = "true";
  }
  if (*pcVar6 == '\0') {
    uVar5 = 0;
  }
  else {
    uVar5 = 0xffffffffffffffff;
    do {
      uVar5 = uVar5 + 1;
    } while (pcVar6[uVar5] != '\0');
  }
  lVar3 = param_1[2];
  if (lVar3 != 0) {
    uVar2 = *(uint *)(lVar3 + 0xc);
    uStack_10 = uVar5;
    if ((-1 < (int)uVar2) && (uVar2 < uVar5)) {
      uStack_10 = (ulonglong)uVar2;
    }
    pcStack_18 = pcVar6;
    FUN_180588130(param_1,lVar3,&pcStack_18);
    return;
  }
  puVar4 = (undefined8 *)*param_1;
  lVar3 = puVar4[2];
  uVar1 = lVar3 + uVar5;
  if ((ulonglong)puVar4[3] < uVar1) {
    (**(code **)*puVar4)(puVar4,uVar1);
  }
  puVar4[2] = uVar1;
                    /* WARNING: Could not recover jumptable at 0x0001805867e4. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  memmove(puVar4[1] + lVar3,pcVar6,uVar5);
  return;
}

