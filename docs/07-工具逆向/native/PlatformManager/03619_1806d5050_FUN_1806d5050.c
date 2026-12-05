
undefined1 *
FUN_1806d5050(longlong param_1,undefined1 *param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  char *pcVar2;
  longlong lVar3;
  
  iVar1 = *(int *)(param_1 + 0x3c);
  if (iVar1 == 0xb) {
    lVar3 = *(longlong *)(param_1 + 0x68);
  }
  else {
    if (iVar1 != 0xe) {
      pcVar2 = *(char **)(&UNK_180762d40 + (longlong)iVar1 * 8);
      *(undefined8 *)(param_2 + 0x18) = 0xf;
      *(undefined8 *)(param_2 + 0x10) = 0;
      *param_2 = 0;
      if (*pcVar2 != '\0') {
        lVar3 = -1;
        do {
          lVar3 = lVar3 + 1;
        } while (pcVar2[lVar3] != '\0');
      }
      FUN_180577de0(param_2);
      return param_2;
    }
    lVar3 = *(longlong *)(param_1 + 0x70);
  }
  FUN_1805fb7b0(param_2,&UNK_1807cfcb0,*(undefined8 *)(lVar3 + 8),param_4,0);
  return param_2;
}

