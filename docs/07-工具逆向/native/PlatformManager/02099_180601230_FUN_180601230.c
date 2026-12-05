
void FUN_180601230(longlong param_1,longlong *param_2,longlong param_3)

{
  char *pcVar1;
  undefined8 *puVar2;
  longlong lVar3;
  longlong lVar4;
  
  *param_2 = *param_2 + 1;
  pcVar1 = (char *)*param_2;
  if ((((*pcVar1 == 'a') && (*param_2 = (longlong)(pcVar1 + 1), pcVar1[1] == 'l')) &&
      (*param_2 = (longlong)(pcVar1 + 2), pcVar1[2] == 's')) &&
     (*param_2 = (longlong)(pcVar1 + 3), pcVar1[3] == 'e')) {
    *param_2 = (longlong)(pcVar1 + 4);
    if (*(longlong *)(param_3 + 0x40) - *(longlong *)(param_3 + 0x38) < 0x10) {
      FUN_1805fdf10(param_3 + 0x20);
    }
    puVar2 = *(undefined8 **)(param_3 + 0x38);
    *(undefined8 **)(param_3 + 0x38) = puVar2 + 2;
    if (puVar2 != (undefined8 *)0x0) {
      *puVar2 = 0;
      puVar2[1] = 0;
      *(undefined2 *)((longlong)puVar2 + 0xe) = 9;
      return;
    }
  }
  else {
    lVar3 = *param_2;
    lVar4 = param_2[1];
    *(undefined4 *)(param_1 + 0x30) = 3;
    *(longlong *)(param_1 + 0x38) = lVar3 - lVar4;
  }
  return;
}

