
void FUN_180033220(longlong *param_1)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  longlong lVar3;
  ulonglong uVar4;
  
  puVar1 = (undefined8 *)param_1[1];
  lVar3 = ((longlong)puVar1 - *param_1) +
          SUB168(SEXT816(-0x7777777777777777) * SEXT816((longlong)puVar1 - *param_1),8);
  uVar4 = (lVar3 >> 6) - (lVar3 >> 0x3f);
  if (uVar4 < 5) {
    if (uVar4 < 4) {
      FUN_180035860(param_1,4 - uVar4);
      lVar3 = param_1[1] - *param_1;
      lVar3 = lVar3 + SUB168(SEXT816(-0x7777777777777777) * SEXT816(lVar3),8);
      FUN_180037ee0(param_1[1],4 - ((lVar3 >> 6) - (lVar3 >> 0x3f)));
      lVar3 = SUB168(SEXT816(-0x7777777777777777) * SEXT816(param_1[1] - *param_1),8) +
              (param_1[1] - *param_1);
      param_1[1] = param_1[1] + (4 - ((lVar3 >> 6) - (lVar3 >> 0x3f))) * 0x78;
    }
  }
  else {
    for (puVar2 = puVar1 + (4 - uVar4) * 0xf; puVar2 != puVar1; puVar2 = puVar2 + 0xf) {
      (**(code **)*puVar2)(puVar2,0);
    }
    param_1[1] = (longlong)(puVar1 + (4 - uVar4) * 0xf);
  }
  return;
}

