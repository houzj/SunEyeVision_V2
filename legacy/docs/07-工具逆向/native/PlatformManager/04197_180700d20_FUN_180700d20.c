
void FUN_180700d20(char *param_1)

{
  byte bVar1;
  char *pcVar2;
  longlong lVar3;
  char *pcVar4;
  longlong lVar5;
  
  lVar3 = strchr(param_1,0x2e);
  if (lVar3 == 0) {
    while (((byte)(*param_1 - 0x2bU) < 0x3b &&
           ((0x400000004007fe5U >> ((longlong)(char)(*param_1 - 0x2bU) & 0x3fU) & 1) != 0))) {
      param_1 = param_1 + 1;
    }
    if (*param_1 != '\0') {
      *param_1 = '.';
      bVar1 = param_1[1] - 0x2b;
      if (((0x3a < bVar1) || ((0x400000004007fe5U >> ((longlong)(char)bVar1 & 0x3fU) & 1) == 0)) &&
         (pcVar4 = param_1 + 1, param_1[1] != '\0')) {
        do {
          pcVar2 = pcVar4 + 1;
          pcVar4 = pcVar4 + 1;
          bVar1 = *pcVar2 - 0x2b;
          if ((bVar1 < 0x3b) && ((0x400000004007fe5U >> ((longlong)(char)bVar1 & 0x3fU) & 1) != 0))
          break;
        } while (*pcVar2 != '\0');
        lVar3 = -1;
        do {
          lVar5 = lVar3;
          lVar3 = lVar5 + 1;
        } while (pcVar4[lVar3] != '\0');
                    /* WARNING: Could not recover jumptable at 0x000180700dc8. Too many branches */
                    /* WARNING: Treating indirect jump as call */
        memmove(param_1 + 1,pcVar4,lVar5 + 2);
        return;
      }
    }
  }
  return;
}

