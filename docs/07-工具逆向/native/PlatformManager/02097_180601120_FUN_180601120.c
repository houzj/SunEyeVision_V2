
void FUN_180601120(longlong param_1,longlong *param_2,undefined8 param_3)

{
  char *pcVar1;
  longlong lVar2;
  longlong lVar3;
  char cVar4;
  
  *param_2 = *param_2 + 1;
  pcVar1 = (char *)*param_2;
  if (((*pcVar1 == 'u') && (*param_2 = (longlong)(pcVar1 + 1), pcVar1[1] == 'l')) &&
     (*param_2 = (longlong)(pcVar1 + 2), pcVar1[2] == 'l')) {
    *param_2 = (longlong)(pcVar1 + 3);
    cVar4 = FUN_1805fd6d0(param_3);
    if (cVar4 == '\0') {
      lVar2 = *param_2;
      lVar3 = param_2[1];
      *(undefined4 *)(param_1 + 0x30) = 0x10;
      *(longlong *)(param_1 + 0x38) = lVar2 - lVar3;
      return;
    }
  }
  else {
    lVar2 = *param_2;
    lVar3 = param_2[1];
    *(undefined4 *)(param_1 + 0x30) = 3;
    *(longlong *)(param_1 + 0x38) = lVar2 - lVar3;
  }
  return;
}

