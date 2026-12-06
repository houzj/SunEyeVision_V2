
char * FUN_1806ae940(char *param_1,int param_2)

{
  int iVar1;
  char cVar2;
  
  if ((param_1 == (char *)0x0) || (cVar2 = *param_1, cVar2 == '\0')) {
    return (char *)0x0;
  }
  if (param_2 != 1) {
    while (((iVar1 = isspace(cVar2), iVar1 != 0 || (cVar2 == '\n')) || (cVar2 == '\r'))) {
      cVar2 = param_1[1];
      param_1 = param_1 + 1;
      if (cVar2 == '\0') {
        return param_1;
      }
    }
    return param_1;
  }
  do {
    if (cVar2 == -0x11) {
      if ((param_1[1] == -0x45) && (param_1[2] == -0x41)) {
        param_1 = param_1 + 3;
      }
      else {
        if (param_1[1] != -0x41) goto code_r0x0001806ae9a0;
        if (param_1[2] == -0x42) {
          param_1 = param_1 + 3;
        }
        else {
          if (param_1[2] != -0x41) goto code_r0x0001806ae9a0;
          param_1 = param_1 + 3;
        }
      }
    }
    else {
code_r0x0001806ae9a0:
      iVar1 = isspace(cVar2);
      if (((iVar1 == 0) && (cVar2 != '\n')) && (cVar2 != '\r')) {
        return param_1;
      }
      param_1 = param_1 + 1;
    }
    cVar2 = *param_1;
    if (cVar2 == '\0') {
      return param_1;
    }
  } while( true );
}

