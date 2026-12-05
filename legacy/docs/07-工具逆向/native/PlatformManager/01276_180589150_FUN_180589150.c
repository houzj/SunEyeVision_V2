
/* WARNING: Possible PIC construction at 0x0001805891d1: Changing call to branch */
/* WARNING: Possible PIC construction at 0x00018058924e: Changing call to branch */
/* WARNING: Possible PIC construction at 0x000180589290: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x000180589253) */
/* WARNING: Removing unreachable block (ram,0x0001805891d6) */
/* WARNING: Removing unreachable block (ram,0x000180588d70) */
/* WARNING: Removing unreachable block (ram,0x000180588daf) */
/* WARNING: Removing unreachable block (ram,0x000180588dc0) */
/* WARNING: Removing unreachable block (ram,0x000180588e01) */
/* WARNING: Removing unreachable block (ram,0x000180588e11) */
/* WARNING: Removing unreachable block (ram,0x000180588e07) */
/* WARNING: Removing unreachable block (ram,0x000180588e2a) */
/* WARNING: Removing unreachable block (ram,0x000180589295) */

void FUN_180589150(longlong *param_1,uint *param_2,ulonglong *param_3)

{
  char cVar1;
  uint uVar2;
  undefined8 *puVar3;
  int iVar4;
  longlong lVar5;
  longlong lVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  longlong lStackX_10;
  
  puVar3 = (undefined8 *)*param_1;
  uVar7 = *param_3;
  if (uVar7 < *param_2) {
    uVar8 = *param_2 - uVar7;
    lVar6 = puVar3[2];
    uVar7 = uVar8 + lVar6 + uVar7;
    if ((ulonglong)puVar3[3] < uVar7) {
      (**(code **)*puVar3)(puVar3,uVar7);
    }
    uVar2 = param_2[2];
    puVar3[2] = uVar7;
    cVar1 = (char)param_2[1];
    lStackX_10 = puVar3[1] + lVar6;
    lVar6 = lStackX_10;
    if (uVar2 == 2) {
      iVar4 = (int)cVar1;
    }
    else if (uVar2 == 3) {
      iVar4 = (int)cVar1;
      uVar8 = uVar8 >> 1;
    }
    else {
      FUN_180589df0(param_3,&lStackX_10);
      iVar4 = (int)cVar1;
      lVar6 = lStackX_10;
    }
  }
  else {
    lVar6 = puVar3[2];
    uVar7 = lVar6 + uVar7;
    if ((ulonglong)puVar3[3] < uVar7) {
      (**(code **)*puVar3)(puVar3,uVar7);
    }
    puVar3[2] = uVar7;
    lVar6 = puVar3[1] + lVar6;
    if (param_3[2] != 0) {
      uVar7 = param_3[1];
      lVar5 = (param_3[2] - uVar7) + uVar7;
      memmove(lVar6,uVar7,lVar5);
      lVar6 = lVar6 + lVar5;
    }
    uVar8 = param_3[4];
    iVar4 = (int)(char)param_3[3];
  }
                    /* WARNING: Could not recover jumptable at 0x000180746610. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  memset(lVar6,iVar4,uVar8);
  return;
}

