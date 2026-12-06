
int FUN_1806aaa50(longlong param_1,undefined8 *param_2)

{
  ulonglong uVar1;
  char cVar2;
  int iVar3;
  undefined8 *puVar4;
  undefined8 uVar5;
  ulonglong uVar6;
  longlong lVar7;
  
  uVar1 = param_2[2];
  uVar6 = *(longlong *)(param_1 + 0x38) + uVar1;
  if (uVar1 < uVar6) {
    FUN_180581f70(param_2,uVar6 - uVar1,0);
  }
  else {
    param_2[2] = uVar6;
    puVar4 = param_2;
    if (0xf < (ulonglong)param_2[3]) {
      puVar4 = (undefined8 *)*param_2;
    }
    *(undefined1 *)((longlong)puVar4 + uVar6) = 0;
  }
  puVar4 = param_2;
  if (0xf < (ulonglong)param_2[3]) {
    puVar4 = (undefined8 *)*param_2;
    param_2 = (undefined8 *)*param_2;
  }
  lVar7 = -1;
  do {
    lVar7 = lVar7 + 1;
  } while (*(char *)((longlong)param_2 + lVar7) != '\0');
  iVar3 = FUN_1806aab30(param_1,lVar7 + (longlong)puVar4,*(undefined8 *)(param_1 + 0x38));
  if (iVar3 == 0) {
    iVar3 = 0;
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar5 = FUN_18057a310();
      FUN_18057a4b0(uVar5,4,&UNK_1807ec228,&UNK_1807ec268,0x112);
    }
  }
  return iVar3;
}

