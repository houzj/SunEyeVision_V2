
undefined1 * FUN_1806aeaf0(undefined1 *param_1,undefined1 *param_2,undefined4 *param_3,int param_4)

{
  char cVar1;
  int iVar2;
  char *pcVar3;
  int iVar4;
  undefined8 *puVar5;
  int iVar6;
  longlong lVar7;
  
  iVar6 = 0;
  cVar1 = param_1[1];
  *param_3 = 0;
  if (cVar1 == '#') {
    if (param_1[2] != '\0') {
      iVar4 = 1;
      if (param_1[2] == 'x') {
        if (param_1[3] == '\0') {
          return (undefined1 *)0x0;
        }
        pcVar3 = (char *)strchr(param_1 + 3,0x3b);
        if (pcVar3 == (char *)0x0) {
          return (undefined1 *)0x0;
        }
        if (*pcVar3 == '\0') {
          return (undefined1 *)0x0;
        }
        lVar7 = (longlong)pcVar3 - (longlong)param_1;
        cVar1 = pcVar3[-1];
        while (cVar1 != 'x') {
          if ((byte)(cVar1 - 0x30U) < 10) {
            iVar2 = cVar1 + -0x30;
          }
          else if ((byte)(cVar1 + 0x9fU) < 6) {
            iVar2 = cVar1 + -0x57;
          }
          else {
            if (5 < (byte)(cVar1 + 0xbfU)) {
              return (undefined1 *)0x0;
            }
            iVar2 = cVar1 + -0x37;
          }
          iVar6 = iVar6 + iVar2 * iVar4;
          iVar4 = iVar4 << 4;
          cVar1 = pcVar3[-2];
          pcVar3 = pcVar3 + -1;
        }
      }
      else {
        pcVar3 = (char *)strchr(param_1 + 2,0x3b);
        if (pcVar3 == (char *)0x0) {
          return (undefined1 *)0x0;
        }
        if (*pcVar3 == '\0') {
          return (undefined1 *)0x0;
        }
        lVar7 = (longlong)pcVar3 - (longlong)param_1;
        cVar1 = pcVar3[-1];
        iVar6 = 0;
        while (cVar1 != '#') {
          if (9 < (byte)(cVar1 - 0x30U)) {
            return (undefined1 *)0x0;
          }
          iVar2 = (cVar1 + -0x30) * iVar4;
          iVar4 = iVar4 * 10;
          iVar6 = iVar6 + iVar2;
          cVar1 = pcVar3[-2];
          pcVar3 = pcVar3 + -1;
        }
      }
      if (param_4 == 1) {
        FUN_1806ae6e0(iVar6,param_2,param_3);
        return param_1 + lVar7 + 1;
      }
      *param_2 = (char)iVar6;
      *param_3 = 1;
      return param_1 + lVar7 + 1;
    }
  }
  puVar5 = (undefined8 *)0x180856ea0;
  do {
    iVar4 = strncmp(*puVar5,param_1,*(undefined4 *)(puVar5 + 1));
    if (iVar4 == 0) {
      *param_3 = 1;
      *param_2 = *(undefined1 *)((longlong)iVar6 * 0x10 + 0x180856eac);
      return param_1 + *(uint *)((longlong)iVar6 * 0x10 + 0x180856ea8);
    }
    puVar5 = puVar5 + 2;
    iVar6 = iVar6 + 1;
  } while ((longlong)puVar5 < 0x180856ef0);
  *param_2 = *param_1;
  return param_1 + 1;
}

