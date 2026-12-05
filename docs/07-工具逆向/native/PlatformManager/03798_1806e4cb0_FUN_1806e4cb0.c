
void FUN_1806e4cb0(longlong *param_1,ulonglong param_2)

{
  longlong lVar1;
  code *pcVar2;
  ulonglong uVar3;
  longlong lVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  undefined8 *puVar7;
  ulonglong uVar8;
  
  lVar4 = param_1[1];
  lVar1 = *param_1;
  uVar3 = lVar4 - lVar1 >> 3;
  if (param_2 < uVar3) {
    lVar4 = lVar4 + (param_2 - uVar3) * 8;
  }
  else {
    if (param_2 <= uVar3) {
      return;
    }
    uVar6 = param_2 - uVar3;
    if ((ulonglong)(param_1[2] - lVar4 >> 3) < uVar6) {
      if (0x1fffffffffffffff - uVar3 < uVar6) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807c9fb0);
        pcVar2 = (code *)swi(3);
        (*pcVar2)();
        return;
      }
      uVar5 = param_1[2] - lVar1 >> 3;
      uVar8 = 0x1fffffffffffffff - (uVar5 >> 1);
      if (uVar8 < uVar5) {
        uVar5 = 0;
      }
      else {
        uVar5 = uVar5 + (uVar5 >> 1);
      }
      if (uVar5 < uVar3 + uVar6) {
        uVar5 = uVar3 + uVar6;
      }
      FUN_1806e1920(param_1,uVar5,uVar8,lVar1,0xfffffffffffffffe);
    }
    puVar7 = (undefined8 *)param_1[1];
    lVar4 = param_2 - ((longlong)puVar7 - *param_1 >> 3);
    if (lVar4 != 0) {
      for (; lVar4 != 0; lVar4 = lVar4 + -1) {
        *puVar7 = 0;
        puVar7 = puVar7 + 1;
      }
    }
    lVar4 = param_1[1] + (param_2 - (param_1[1] - *param_1 >> 3)) * 8;
  }
  param_1[1] = lVar4;
  return;
}

