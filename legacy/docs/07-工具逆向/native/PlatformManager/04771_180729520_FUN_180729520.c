
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180729520(longlong param_1,char param_2)

{
  char cVar1;
  uint uVar2;
  undefined8 uVar3;
  undefined1 auStack_108 [32];
  undefined8 uStack_e8;
  undefined1 uStack_e0;
  undefined7 uStack_df;
  undefined8 uStack_d0;
  ulonglong uStack_c8;
  undefined1 uStack_c0;
  undefined7 uStack_bf;
  undefined8 uStack_b0;
  ulonglong uStack_a8;
  undefined1 uStack_a0;
  undefined7 uStack_9f;
  undefined8 uStack_90;
  ulonglong uStack_88;
  undefined1 uStack_80;
  undefined7 uStack_7f;
  undefined8 uStack_70;
  ulonglong uStack_68;
  undefined1 uStack_60;
  undefined7 uStack_5f;
  undefined8 uStack_50;
  ulonglong uStack_48;
  undefined1 uStack_40;
  undefined7 uStack_3f;
  undefined8 uStack_30;
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_e8 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_108;
  cVar1 = *(char *)(param_1 + 0x80);
  do {
    if (cVar1 == '\0') {
      uStack_28 = 0xf;
      uStack_30 = 0;
      uStack_40 = 0;
      FUN_180577de0(&uStack_40,&UNK_180770c80,0x19);
      (**(code **)(**(longlong **)(param_1 + 0x78) + 8))
                (*(longlong **)(param_1 + 0x78),*(undefined4 *)(param_1 + 0x9c),
                 *(undefined4 *)(param_1 + 0xa0),&uStack_40);
      if (0xf < uStack_28) {
        uVar3 = CONCAT71(uStack_3f,uStack_40);
code_r0x0001807299e6:
        func_0x000180745cac(uVar3);
      }
code_r0x0001807299eb:
      FUN_180745b60(uStack_20 ^ (ulonglong)auStack_108);
      return;
    }
    if (cVar1 == '\n') {
      if (*(char *)(param_1 + 0xbd) == '\0') {
        uStack_68 = 0xf;
        uStack_70 = 0;
        uStack_80 = 0;
        FUN_180577de0(&uStack_80,&UNK_180770ca0,0x2d);
        (**(code **)(**(longlong **)(param_1 + 0x78) + 8))
                  (*(longlong **)(param_1 + 0x78),*(undefined4 *)(param_1 + 0x9c),
                   *(undefined4 *)(param_1 + 0xa0),&uStack_80);
        if (uStack_68 < 0x10) goto code_r0x0001807299eb;
        uVar3 = CONCAT71(uStack_7f,uStack_80);
        goto code_r0x0001807299e6;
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
        FUN_18072a8e0(param_1);
      }
    }
    else if (cVar1 == '\\') {
      func_0x00018072a1d0(param_1);
      cVar1 = *(char *)(param_1 + 0x80);
      if (((((byte)(cVar1 - 0x3fU) < 0x38) &&
           ((0xa8808c20000001U >> ((longlong)(char)(cVar1 - 0x3fU) & 0x3fU) & 1) != 0)) ||
          (cVar1 == '\'')) || ((cVar1 == '\"' || ((byte)(cVar1 - 0x30U) < 8)))) {
code_r0x0001807295c6:
        func_0x00018072a1d0(param_1);
      }
      else if (cVar1 == 'x') {
        func_0x00018072a1d0(param_1);
        cVar1 = *(char *)(param_1 + 0x80);
        if ((((byte)(cVar1 - 0x30U) < 10) || ((byte)(cVar1 + 0x9fU) < 6)) ||
           ((byte)(cVar1 + 0xbfU) < 6)) goto code_r0x0001807295c6;
        uStack_48 = 0xf;
        uStack_50 = 0;
        uStack_60 = 0;
        FUN_180577de0(&uStack_60,&UNK_180770cd0,0x28);
        (**(code **)(**(longlong **)(param_1 + 0x78) + 8))
                  (*(longlong **)(param_1 + 0x78),*(undefined4 *)(param_1 + 0x9c),
                   *(undefined4 *)(param_1 + 0xa0),&uStack_60);
        if (0xf < uStack_48) {
          func_0x000180745cac(CONCAT71(uStack_5f,uStack_60));
        }
      }
      else if (cVar1 == 'u') {
        func_0x00018072a1d0(param_1);
        cVar1 = *(char *)(param_1 + 0x80);
        if ((((byte)(cVar1 - 0x30U) < 10) || ((byte)(cVar1 + 0x9fU) < 6)) ||
           ((byte)(cVar1 + 0xbfU) < 6)) {
          func_0x00018072a1d0(param_1);
          cVar1 = *(char *)(param_1 + 0x80);
          if ((((byte)(cVar1 - 0x30U) < 10) || ((byte)(cVar1 + 0x9fU) < 6)) ||
             ((byte)(cVar1 + 0xbfU) < 6)) {
            func_0x00018072a1d0(param_1);
            cVar1 = *(char *)(param_1 + 0x80);
            if ((((byte)(cVar1 - 0x30U) < 10) || ((byte)(cVar1 + 0x9fU) < 6)) ||
               ((byte)(cVar1 + 0xbfU) < 6)) {
              func_0x00018072a1d0(param_1);
              cVar1 = *(char *)(param_1 + 0x80);
              if ((((byte)(cVar1 - 0x30U) < 10) || ((byte)(cVar1 + 0x9fU) < 6)) ||
                 ((byte)(cVar1 + 0xbfU) < 6)) goto code_r0x0001807295c6;
            }
          }
        }
        uStack_88 = 0xf;
        uStack_90 = 0;
        uStack_a0 = 0;
        FUN_180577de0(&uStack_a0,&UNK_180770d00,0x30);
        (**(code **)(**(longlong **)(param_1 + 0x78) + 8))
                  (*(longlong **)(param_1 + 0x78),*(undefined4 *)(param_1 + 0x9c),
                   *(undefined4 *)(param_1 + 0xa0),&uStack_a0);
        if (0xf < uStack_88) {
          func_0x000180745cac(CONCAT71(uStack_9f,uStack_a0));
        }
      }
      else if (cVar1 == 'U') {
        func_0x00018072a1d0(param_1);
        if ((*(char *)(param_1 + 0x80) == '0') &&
           (func_0x00018072a1d0(param_1), *(char *)(param_1 + 0x80) == '0')) {
          func_0x00018072a1d0(param_1);
          if ((*(char *)(param_1 + 0x80) == '0') || (*(char *)(param_1 + 0x80) == '1')) {
            func_0x00018072a1d0(param_1);
            cVar1 = FUN_180728c40(param_1);
            if ((((cVar1 != '\0') && (cVar1 = FUN_180728c40(param_1), cVar1 != '\0')) &&
                (cVar1 = FUN_180728c40(param_1), cVar1 != '\0')) &&
               ((cVar1 = FUN_180728c40(param_1), cVar1 != '\0' &&
                (cVar1 = FUN_180728c40(param_1), cVar1 != '\0')))) goto code_r0x00018072992e;
          }
        }
        uStack_c8 = 0xf;
        uStack_d0 = 0;
        uStack_e0 = 0;
        FUN_180577de0(&uStack_e0,&UNK_180770d38,0x3d);
        (**(code **)(**(longlong **)(param_1 + 0x78) + 8))
                  (*(longlong **)(param_1 + 0x78),*(undefined4 *)(param_1 + 0x9c),
                   *(undefined4 *)(param_1 + 0xa0),&uStack_e0);
        if (0xf < uStack_c8) {
          func_0x000180745cac(CONCAT71(uStack_df,uStack_e0));
        }
      }
      else {
        uStack_a8 = 0xf;
        uStack_b0 = 0;
        uStack_c0 = 0;
        FUN_180577de0(&uStack_c0,&UNK_180770d78,0x2a);
        (**(code **)(**(longlong **)(param_1 + 0x78) + 8))
                  (*(longlong **)(param_1 + 0x78),*(undefined4 *)(param_1 + 0x9c),
                   *(undefined4 *)(param_1 + 0xa0),&uStack_c0);
        if (0xf < uStack_a8) {
          func_0x000180745cac(CONCAT71(uStack_bf,uStack_c0));
        }
      }
    }
    else {
      if (*(char *)(param_1 + 0x80) == param_2) {
        func_0x00018072a1d0(param_1);
        goto code_r0x0001807299eb;
      }
      func_0x00018072a1d0(param_1);
    }
code_r0x00018072992e:
    cVar1 = *(char *)(param_1 + 0x80);
  } while( true );
}

