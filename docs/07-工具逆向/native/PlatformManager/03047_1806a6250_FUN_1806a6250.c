
undefined1 *
FUN_1806a6250(undefined1 *param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  char *pcVar1;
  longlong lVar2;
  longlong lVar3;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  pcVar1 = (char *)*param_2;
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  lVar2 = 0;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  lVar3 = lVar2;
  if (*pcVar1 != '\0') {
    lVar3 = -1;
    do {
      lVar3 = lVar3 + 1;
    } while (pcVar1[lVar3] != '\0');
  }
  FUN_180577de0(param_1,pcVar1,lVar3,param_4,0xfffffffffffffffe);
  pcVar1 = (char *)param_2[1];
  *(undefined8 *)(param_1 + 0x38) = 0xf;
  *(undefined8 *)(param_1 + 0x30) = 0;
  param_1[0x20] = 0;
  if (*pcVar1 != '\0') {
    lVar2 = -1;
    do {
      lVar2 = lVar2 + 1;
    } while (pcVar1[lVar2] != '\0');
  }
  FUN_180577de0(param_1 + 0x20,pcVar1,lVar2,param_4,uVar4);
  return param_1;
}

