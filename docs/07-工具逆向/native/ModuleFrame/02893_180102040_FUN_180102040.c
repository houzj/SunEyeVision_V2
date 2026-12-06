
char * FUN_180102040(uint *param_1,char *param_2,char *param_3,uint param_4,int *param_5)

{
  char cVar1;
  char cVar2;
  int iVar3;
  char *_Str1;
  size_t _MaxCount;
  
  cVar1 = *param_3;
  _MaxCount = 0xffffffffffffffff;
  do {
    _MaxCount = _MaxCount + 1;
  } while (param_3[_MaxCount] != '\0');
  cVar2 = *param_2;
  _Str1 = param_2;
  while( true ) {
    if (cVar2 == '\0') {
      return (char *)0x0;
    }
    if ((cVar2 == cVar1) && (iVar3 = strncmp(_Str1,param_3,_MaxCount), iVar3 == 0)) break;
    if (*_Str1 == '\n') {
      *param_5 = *param_5 + 1;
    }
    cVar2 = _Str1[1];
    _Str1 = _Str1 + 1;
  }
  if ((*param_1 & 0x200) != 0) {
    operator_delete__(*(void **)(param_1 + 2));
  }
  *(char **)(param_1 + 2) = param_2;
  *(char **)(param_1 + 4) = _Str1;
  *param_1 = param_4 | 0x100;
  return _Str1 + _MaxCount;
}

