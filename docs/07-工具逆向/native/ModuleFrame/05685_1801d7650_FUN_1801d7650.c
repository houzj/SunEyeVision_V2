
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

char FUN_1801d7650(longlong param_1,char param_2,char param_3)

{
  char cVar1;
  bool bVar2;
  uint uVar3;
  undefined1 auStack_58 [32];
  undefined8 local_38;
  undefined1 local_30;
  undefined7 uStack_2f;
  undefined8 local_20;
  ulonglong local_18;
  ulonglong local_10;
  
  local_38 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  bVar2 = false;
  if (param_2 == '\0') {
LAB_1801d7732:
    if (param_3 == '\0') {
      FUN_1801d6d40();
      bVar2 = false;
      if (*(char *)(param_1 + 0x80) == '.') {
        FUN_1801d85a0(param_1);
        goto LAB_1801d7750;
      }
    }
    else {
LAB_1801d7750:
      bVar2 = true;
      FUN_1801d6d40(param_1);
    }
    if ((*(char *)(param_1 + 0x80) == 'e') || (*(char *)(param_1 + 0x80) == 'E')) {
      FUN_1801d85a0(param_1);
      bVar2 = true;
      if ((*(char *)(param_1 + 0x80) == '-') || (*(char *)(param_1 + 0x80) == '+')) {
        FUN_1801d85a0(param_1);
      }
      FUN_1801d69c0(param_1,"\"e\" must be followed by exponent.");
    }
    if ((*(char *)(param_1 + 0xb4) != '\0') &&
       ((*(char *)(param_1 + 0x80) == 'f' || (*(char *)(param_1 + 0x80) == 'F')))) {
      FUN_1801d85a0(param_1);
      bVar2 = true;
    }
  }
  else {
    cVar1 = *(char *)(param_1 + 0x80);
    if ((cVar1 == 'x') || (cVar1 == 'X')) {
      FUN_1801d85a0();
      FUN_1801d6b00(param_1,"\"0x\" must be followed by hex digits.");
    }
    else {
      if (9 < (byte)(cVar1 - 0x30U)) goto LAB_1801d7732;
      FUN_1801d6df0();
      if ((byte)(*(char *)(param_1 + 0x80) - 0x30U) < 10) {
        local_18 = 0xf;
        local_20 = 0;
        local_30 = 0;
        FUN_180006300(&local_30,"Numbers starting with leading zero must be in octal.",0x34);
        (**(code **)(**(longlong **)(param_1 + 0x78) + 8))
                  (*(longlong **)(param_1 + 0x78),*(undefined4 *)(param_1 + 0x9c),
                   *(undefined4 *)(param_1 + 0xa0),&local_30);
        if (0xf < local_18) {
          operator_delete((void *)CONCAT71(uStack_2f,local_30));
        }
        FUN_1801d6d40(param_1);
      }
    }
  }
  uVar3 = *(byte *)(param_1 + 0x80) - 0x41;
  if ((((byte)uVar3 < 0x3a) && ((0x3ffffff43ffffffU >> ((ulonglong)uVar3 & 0x3f) & 1) != 0)) &&
     (*(char *)(param_1 + 0xbc) != '\0')) {
    local_18 = 0xf;
    local_20 = 0;
    local_30 = 0;
    FUN_180006300(&local_30,"Need space between number and identifier.",0x29);
    (**(code **)(**(longlong **)(param_1 + 0x78) + 8))
              (*(longlong **)(param_1 + 0x78),*(undefined4 *)(param_1 + 0x9c),
               *(undefined4 *)(param_1 + 0xa0),&local_30);
  }
  else {
    if (*(byte *)(param_1 + 0x80) != 0x2e) goto LAB_1801d78bd;
    local_18 = 0xf;
    local_20 = 0;
    local_30 = 0;
    if (bVar2) {
      FUN_180006300(&local_30,"Already saw decimal point or exponent; can\'t have another one.",0x3e
                   );
      (**(code **)(**(longlong **)(param_1 + 0x78) + 8))
                (*(longlong **)(param_1 + 0x78),*(undefined4 *)(param_1 + 0x9c),
                 *(undefined4 *)(param_1 + 0xa0),&local_30);
    }
    else {
      FUN_180006300(&local_30,"Hex and octal numbers must be integers.",0x27);
      (**(code **)(**(longlong **)(param_1 + 0x78) + 8))
                (*(longlong **)(param_1 + 0x78),*(undefined4 *)(param_1 + 0x9c),
                 *(undefined4 *)(param_1 + 0xa0),&local_30);
    }
  }
  if (0xf < local_18) {
    operator_delete((void *)CONCAT71(uStack_2f,local_30));
  }
LAB_1801d78bd:
  return bVar2 + '\x03';
}

