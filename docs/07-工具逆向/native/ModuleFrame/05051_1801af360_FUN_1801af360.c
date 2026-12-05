
void FUN_1801af360(char *param_1)

{
  byte bVar1;
  char *pcVar2;
  char *pcVar3;
  longlong lVar4;
  longlong lVar5;
  
  pcVar3 = strchr(param_1,0x2e);
  if (pcVar3 == (char *)0x0) {
    while (((byte)(*param_1 - 0x2bU) < 0x3b &&
           ((0x400000004007fe5U >> ((longlong)(char)(*param_1 - 0x2bU) & 0x3fU) & 1) != 0))) {
      param_1 = param_1 + 1;
    }
    if (*param_1 != '\0') {
      *param_1 = '.';
      bVar1 = param_1[1] - 0x2b;
      if (((0x3a < bVar1) || ((0x400000004007fe5U >> ((longlong)(char)bVar1 & 0x3fU) & 1) == 0)) &&
         (pcVar3 = param_1 + 1, param_1[1] != '\0')) {
        do {
          pcVar2 = pcVar3 + 1;
          pcVar3 = pcVar3 + 1;
          bVar1 = *pcVar2 - 0x2b;
          if ((bVar1 < 0x3b) && ((0x400000004007fe5U >> ((longlong)(char)bVar1 & 0x3fU) & 1) != 0))
          break;
        } while (*pcVar2 != '\0');
        lVar4 = -1;
        do {
          lVar5 = lVar4;
          lVar4 = lVar5 + 1;
        } while (pcVar3[lVar4] != '\0');
                    /* WARNING: Could not recover jumptable at 0x0001801af408. Too many branches */
                    /* WARNING: Treating indirect jump as call */
        memmove(param_1 + 1,pcVar3,lVar5 + 2);
        return;
      }
    }
  }
  return;
}

