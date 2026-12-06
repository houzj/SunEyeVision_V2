
void FUN_18001ac40(longlong *param_1,char param_2)

{
  ulonglong uVar1;
  uint uVar2;
  longlong lVar3;
  undefined8 *puVar4;
  ulonglong _Size;
  char *_Src;
  char *local_18;
  ulonglong local_10;
  
  _Src = "false";
  if (param_2 != '\0') {
    _Src = "true";
  }
  if (*_Src == '\0') {
    _Size = 0;
  }
  else {
    _Size = 0xffffffffffffffff;
    do {
      _Size = _Size + 1;
    } while (_Src[_Size] != '\0');
  }
  lVar3 = param_1[2];
  if (lVar3 != 0) {
    uVar2 = *(uint *)(lVar3 + 0xc);
    local_10 = _Size;
    if ((-1 < (int)uVar2) && (uVar2 < _Size)) {
      local_10 = (ulonglong)uVar2;
    }
    local_18 = _Src;
    FUN_18001c110(param_1,lVar3,&local_18);
    return;
  }
  puVar4 = (undefined8 *)*param_1;
  lVar3 = puVar4[2];
  uVar1 = lVar3 + _Size;
  if ((ulonglong)puVar4[3] < uVar1) {
    (**(code **)*puVar4)(puVar4,uVar1);
  }
  puVar4[2] = uVar1;
                    /* WARNING: Could not recover jumptable at 0x00018001ad04. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  memmove((void *)(puVar4[1] + lVar3),_Src,_Size);
  return;
}

