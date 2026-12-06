
void FUN_18064c770(longlong *param_1,char param_2)

{
  char *pcVar1;
  uint uVar2;
  longlong lVar3;
  undefined8 *puVar4;
  short *psVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  char *pcStack_28;
  ulonglong uStack_20;
  
  pcStack_28 = "false";
  if (param_2 != '\0') {
    pcStack_28 = "true";
  }
  uVar8 = 0;
  uVar7 = uVar8;
  if (*pcStack_28 != '\0') {
    uVar7 = 0xffffffffffffffff;
    do {
      uVar7 = uVar7 + 1;
    } while (pcStack_28[uVar7] != '\0');
  }
  lVar3 = param_1[2];
  if (lVar3 == 0) {
    puVar4 = (undefined8 *)*param_1;
    lVar3 = puVar4[2];
    uVar6 = lVar3 + uVar7;
    if ((ulonglong)puVar4[3] < uVar6) {
      (**(code **)*puVar4)(puVar4,uVar6);
    }
    puVar4[2] = uVar6;
    psVar5 = (short *)(puVar4[1] + lVar3 * 2);
    uVar6 = (longlong)(pcStack_28 + uVar7) - (longlong)pcStack_28;
    if (pcStack_28 + uVar7 < pcStack_28) {
      uVar6 = uVar8;
    }
    if (uVar6 != 0) {
      do {
        pcVar1 = pcStack_28 + uVar8;
        uVar8 = uVar8 + 1;
        *psVar5 = (short)*pcVar1;
        psVar5 = psVar5 + 1;
      } while (uVar8 != uVar6);
    }
    return;
  }
  uVar2 = *(uint *)(lVar3 + 0xc);
  uStack_20 = uVar7;
  if ((-1 < (int)uVar2) && (uVar2 < uVar7)) {
    uStack_20 = (ulonglong)uVar2;
  }
  FUN_18064eb20(param_1,lVar3,&pcStack_28);
  return;
}

