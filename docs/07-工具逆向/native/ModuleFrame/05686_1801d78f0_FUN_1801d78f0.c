
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801d78f0(longlong param_1,char param_2)

{
  char cVar1;
  uint uVar2;
  void *pvVar3;
  undefined1 auStack_108 [32];
  undefined8 local_e8;
  undefined1 local_e0;
  undefined7 uStack_df;
  undefined8 local_d0;
  ulonglong local_c8;
  undefined1 local_c0;
  undefined7 uStack_bf;
  undefined8 local_b0;
  ulonglong local_a8;
  undefined1 local_a0;
  undefined7 uStack_9f;
  undefined8 local_90;
  ulonglong local_88;
  undefined1 local_80;
  undefined7 uStack_7f;
  undefined8 local_70;
  ulonglong local_68;
  undefined1 local_60;
  undefined7 uStack_5f;
  undefined8 local_50;
  ulonglong local_48;
  undefined1 local_40;
  undefined7 uStack_3f;
  undefined8 local_30;
  ulonglong local_28;
  ulonglong local_20;
  
  local_e8 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_108;
  cVar1 = *(char *)(param_1 + 0x80);
  do {
    if (cVar1 == '\0') {
      local_28 = 0xf;
      local_30 = 0;
      local_40 = 0;
      FUN_180006300(&local_40,"Unexpected end of string.",0x19);
      (**(code **)(**(longlong **)(param_1 + 0x78) + 8))
                (*(longlong **)(param_1 + 0x78),*(undefined4 *)(param_1 + 0x9c),
                 *(undefined4 *)(param_1 + 0xa0),&local_40);
      if (0xf < local_28) {
        pvVar3 = (void *)CONCAT71(uStack_3f,local_40);
LAB_1801d7db6:
        operator_delete(pvVar3);
      }
      return;
    }
    if (cVar1 == '\n') {
      if (*(char *)(param_1 + 0xbd) == '\0') {
        local_68 = 0xf;
        local_70 = 0;
        local_80 = 0;
        FUN_180006300(&local_80,"String literals cannot cross line boundaries.",0x2d);
        (**(code **)(**(longlong **)(param_1 + 0x78) + 8))
                  (*(longlong **)(param_1 + 0x78),*(undefined4 *)(param_1 + 0x9c),
                   *(undefined4 *)(param_1 + 0xa0),&local_80);
        if (local_68 < 0x10) {
          return;
        }
        pvVar3 = (void *)CONCAT71(uStack_7f,local_80);
        goto LAB_1801d7db6;
      }
      if (*(char *)(param_1 + 0x80) == '\n') {
        *(int *)(param_1 + 0x9c) = *(int *)(param_1 + 0x9c) + 1;
        *(undefined4 *)(param_1 + 0xa0) = 0;
      }
      else if (*(char *)(param_1 + 0x80) == '\t') {
        uVar2 = *(uint *)(param_1 + 0xa0) & 0x80000007;
        if ((int)uVar2 < 0) {
          uVar2 = (uVar2 - 1 | 0xfffffff8) + 1;
        }
        *(uint *)(param_1 + 0xa0) = (*(uint *)(param_1 + 0xa0) - uVar2) + 8;
      }
      else {
        *(int *)(param_1 + 0xa0) = *(int *)(param_1 + 0xa0) + 1;
      }
      *(int *)(param_1 + 0x94) = *(int *)(param_1 + 0x94) + 1;
      if (*(int *)(param_1 + 0x94) < *(int *)(param_1 + 0x90)) {
        *(undefined1 *)(param_1 + 0x80) =
             *(undefined1 *)((longlong)*(int *)(param_1 + 0x94) + *(longlong *)(param_1 + 0x88));
      }
      else {
        FUN_1801d8cb0(param_1);
      }
    }
    else if (cVar1 == '\\') {
      FUN_1801d85a0(param_1);
      cVar1 = *(char *)(param_1 + 0x80);
      if (((((byte)(cVar1 - 0x3fU) < 0x38) &&
           ((0xa8808c20000001U >> ((longlong)(char)(cVar1 - 0x3fU) & 0x3fU) & 1) != 0)) ||
          (cVar1 == '\'')) || ((cVar1 == '\"' || ((byte)(cVar1 - 0x30U) < 8)))) {
LAB_1801d7996:
        FUN_1801d85a0(param_1);
      }
      else if (cVar1 == 'x') {
        FUN_1801d85a0(param_1);
        cVar1 = *(char *)(param_1 + 0x80);
        if ((((byte)(cVar1 - 0x30U) < 10) || ((byte)(cVar1 + 0x9fU) < 6)) ||
           ((byte)(cVar1 + 0xbfU) < 6)) goto LAB_1801d7996;
        local_48 = 0xf;
        local_50 = 0;
        local_60 = 0;
        FUN_180006300(&local_60,"Expected hex digits for escape sequence.",0x28);
        (**(code **)(**(longlong **)(param_1 + 0x78) + 8))
                  (*(longlong **)(param_1 + 0x78),*(undefined4 *)(param_1 + 0x9c),
                   *(undefined4 *)(param_1 + 0xa0),&local_60);
        if (0xf < local_48) {
          operator_delete((void *)CONCAT71(uStack_5f,local_60));
        }
      }
      else if (cVar1 == 'u') {
        FUN_1801d85a0(param_1);
        cVar1 = *(char *)(param_1 + 0x80);
        if ((((byte)(cVar1 - 0x30U) < 10) || ((byte)(cVar1 + 0x9fU) < 6)) ||
           ((byte)(cVar1 + 0xbfU) < 6)) {
          FUN_1801d85a0(param_1);
          cVar1 = *(char *)(param_1 + 0x80);
          if ((((byte)(cVar1 - 0x30U) < 10) || ((byte)(cVar1 + 0x9fU) < 6)) ||
             ((byte)(cVar1 + 0xbfU) < 6)) {
            FUN_1801d85a0(param_1);
            cVar1 = *(char *)(param_1 + 0x80);
            if ((((byte)(cVar1 - 0x30U) < 10) || ((byte)(cVar1 + 0x9fU) < 6)) ||
               ((byte)(cVar1 + 0xbfU) < 6)) {
              FUN_1801d85a0(param_1);
              cVar1 = *(char *)(param_1 + 0x80);
              if ((((byte)(cVar1 - 0x30U) < 10) || ((byte)(cVar1 + 0x9fU) < 6)) ||
                 ((byte)(cVar1 + 0xbfU) < 6)) goto LAB_1801d7996;
            }
          }
        }
        local_88 = 0xf;
        local_90 = 0;
        local_a0 = 0;
        FUN_180006300(&local_a0,"Expected four hex digits for \\u escape sequence.",0x30);
        (**(code **)(**(longlong **)(param_1 + 0x78) + 8))
                  (*(longlong **)(param_1 + 0x78),*(undefined4 *)(param_1 + 0x9c),
                   *(undefined4 *)(param_1 + 0xa0),&local_a0);
        if (0xf < local_88) {
          operator_delete((void *)CONCAT71(uStack_9f,local_a0));
        }
      }
      else if (cVar1 == 'U') {
        FUN_1801d85a0(param_1);
        if ((*(char *)(param_1 + 0x80) == '0') &&
           (FUN_1801d85a0(param_1), *(char *)(param_1 + 0x80) == '0')) {
          FUN_1801d85a0(param_1);
          if ((*(char *)(param_1 + 0x80) == '0') || (*(char *)(param_1 + 0x80) == '1')) {
            FUN_1801d85a0(param_1);
            cVar1 = FUN_1801d7010(param_1);
            if ((((cVar1 != '\0') && (cVar1 = FUN_1801d7010(param_1), cVar1 != '\0')) &&
                (cVar1 = FUN_1801d7010(param_1), cVar1 != '\0')) &&
               ((cVar1 = FUN_1801d7010(param_1), cVar1 != '\0' &&
                (cVar1 = FUN_1801d7010(param_1), cVar1 != '\0')))) goto LAB_1801d7cfe;
          }
        }
        local_c8 = 0xf;
        local_d0 = 0;
        local_e0 = 0;
        FUN_180006300(&local_e0,"Expected eight hex digits up to 10ffff for \\U escape sequence",
                      0x3d);
        (**(code **)(**(longlong **)(param_1 + 0x78) + 8))
                  (*(longlong **)(param_1 + 0x78),*(undefined4 *)(param_1 + 0x9c),
                   *(undefined4 *)(param_1 + 0xa0),&local_e0);
        if (0xf < local_c8) {
          operator_delete((void *)CONCAT71(uStack_df,local_e0));
        }
      }
      else {
        local_a8 = 0xf;
        local_b0 = 0;
        local_c0 = 0;
        FUN_180006300(&local_c0,"Invalid escape sequence in string literal.",0x2a);
        (**(code **)(**(longlong **)(param_1 + 0x78) + 8))
                  (*(longlong **)(param_1 + 0x78),*(undefined4 *)(param_1 + 0x9c),
                   *(undefined4 *)(param_1 + 0xa0),&local_c0);
        if (0xf < local_a8) {
          operator_delete((void *)CONCAT71(uStack_bf,local_c0));
        }
      }
    }
    else {
      if (*(char *)(param_1 + 0x80) == param_2) {
        FUN_1801d85a0(param_1);
        return;
      }
      FUN_1801d85a0(param_1);
    }
LAB_1801d7cfe:
    cVar1 = *(char *)(param_1 + 0x80);
  } while( true );
}

