
undefined8 FUN_180596400(undefined8 param_1,undefined8 *param_2)

{
  ulonglong uVar1;
  char cVar2;
  uint uVar3;
  undefined8 uVar4;
  undefined8 *puVar5;
  ulonglong uVar6;
  
  uVar1 = param_2[2];
  puVar5 = param_2;
  if (0xf < (ulonglong)param_2[3]) {
    puVar5 = (undefined8 *)*param_2;
  }
  uVar6 = 6;
  if (uVar1 < 6) {
    uVar6 = uVar1;
  }
  uVar3 = 0;
  if (uVar6 != 0) {
    uVar3 = func_0x00018074660a(puVar5,&UNK_1807cc478);
  }
  if (uVar3 == 0) {
    if (uVar1 < 6) goto code_r0x0001805964a8;
    uVar3 = (uint)(uVar1 != 6);
  }
  if (-1 < (int)uVar3) {
    if (0xf < (ulonglong)param_2[3]) {
      param_2 = (undefined8 *)*param_2;
    }
    uVar6 = 6;
    if (uVar1 < 6) {
      uVar6 = uVar1;
    }
    if (uVar6 != 0) {
      func_0x00018074660a(param_2,&UNK_1807cc50c,uVar6);
    }
    return 0;
  }
code_r0x0001805964a8:
  cVar2 = FUN_18057a5b0(4);
  if (cVar2 != '\0') {
    if (0xf < (ulonglong)param_2[3]) {
      param_2 = (undefined8 *)*param_2;
    }
    uVar4 = FUN_18057a310();
    FUN_18057a4b0(uVar4,4,&UNK_1807cc4c0,&UNK_1807cc4e0,0x2a5,param_2);
  }
  return 0xe0000000;
}

