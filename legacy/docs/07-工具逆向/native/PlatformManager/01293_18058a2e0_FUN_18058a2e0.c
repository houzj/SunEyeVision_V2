
/* WARNING: Possible PIC construction at 0x00018058a3a2: Changing call to branch */
/* WARNING: Possible PIC construction at 0x00018058a3e4: Changing call to branch */
/* WARNING: Removing unreachable block (ram,0x00018058a3a7) */
/* WARNING: Removing unreachable block (ram,0x00018058a3e9) */

void FUN_18058a2e0(longlong *param_1,uint *param_2,ulonglong *param_3)

{
  uint uVar1;
  undefined8 *puVar2;
  longlong lVar3;
  uint uVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  longlong lStackX_10;
  
  puVar2 = (undefined8 *)*param_1;
  uVar6 = *param_3;
  if (*param_2 <= uVar6) {
    lVar3 = puVar2[2];
    uVar6 = lVar3 + uVar6;
    if ((ulonglong)puVar2[3] < uVar6) {
      (**(code **)*puVar2)(puVar2,uVar6);
    }
    puVar2[2] = uVar6;
    lStackX_10 = puVar2[1] + lVar3;
    FUN_18058ad60(param_3,&lStackX_10);
    return;
  }
  uVar5 = *param_2 - uVar6;
  lVar3 = puVar2[2];
  uVar6 = uVar5 + lVar3 + uVar6;
  if ((ulonglong)puVar2[3] < uVar6) {
    (**(code **)*puVar2)(puVar2,uVar6);
  }
  uVar1 = param_2[2];
  puVar2[2] = uVar6;
  uVar4 = param_2[1];
  lStackX_10 = puVar2[1] + lVar3;
  if (uVar1 != 2) {
    if (uVar1 == 3) {
      uVar5 = uVar5 >> 1;
    }
    else {
      FUN_18058ad60(param_3,&lStackX_10);
    }
  }
                    /* WARNING: Could not recover jumptable at 0x000180746610. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  memset(lStackX_10,(int)(char)uVar4,uVar5);
  return;
}

