
undefined8 *
FUN_1805fbff0(longlong param_1,undefined8 *param_2,longlong *param_3,undefined8 param_4)

{
  longlong *plVar1;
  undefined8 *puVar2;
  char *pcVar3;
  undefined8 uVar4;
  ulonglong uVar5;
  longlong lVar6;
  undefined4 uVar7;
  
  *(undefined4 *)(param_1 + 0x30) = 0;
  *(undefined8 *)(param_1 + 0x38) = 0;
  while( true ) {
    uVar5 = func_0x0001805d2dc0(param_3);
    if ((0x20 < (byte)uVar5) || ((0x100002600U >> (uVar5 & 0x3f) & 1) == 0)) break;
    plVar1 = (longlong *)*param_3;
    if (*plVar1 != plVar1[2]) {
      *plVar1 = *plVar1 + 1;
    }
  }
  if (*(int *)(param_1 + 0x30) != 0) goto code_r0x0001805fc0bc;
  puVar2 = (undefined8 *)*param_3;
  pcVar3 = (char *)*puVar2;
  if ((pcVar3 == (char *)puVar2[2]) || (*pcVar3 == '\0')) {
    lVar6 = (longlong)pcVar3 - puVar2[1];
    *(undefined4 *)(param_1 + 0x30) = 1;
  }
  else {
    uVar7 = func_0x0001805fc350(param_1,param_3,param_4);
    if (*(int *)(param_1 + 0x30) != 0) goto code_r0x0001805fc0bc;
    FUN_1805fc300(uVar7,param_3);
    if (*(int *)(param_1 + 0x30) != 0) goto code_r0x0001805fc0bc;
    puVar2 = (undefined8 *)*param_3;
    pcVar3 = (char *)*puVar2;
    if ((pcVar3 == (char *)puVar2[2]) || (*pcVar3 == '\0')) goto code_r0x0001805fc0bc;
    lVar6 = (longlong)pcVar3 - puVar2[1];
    *(undefined4 *)(param_1 + 0x30) = 2;
  }
  *(longlong *)(param_1 + 0x38) = lVar6;
code_r0x0001805fc0bc:
  uVar4 = *(undefined8 *)(param_1 + 0x38);
  *param_2 = *(undefined8 *)(param_1 + 0x30);
  param_2[1] = uVar4;
  *(undefined8 *)(param_1 + 0x18) = *(undefined8 *)(param_1 + 0x10);
  return param_2;
}

