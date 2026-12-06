
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801d8080(undefined4 *param_1)

{
  char cVar1;
  int iVar2;
  uint uVar3;
  undefined4 uVar4;
  undefined8 *puVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  undefined1 auStack_58 [32];
  undefined8 local_38;
  undefined1 local_30;
  undefined7 uStack_2f;
  undefined8 local_20;
  ulonglong local_18;
  ulonglong local_10;
  
  local_38 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_58;
  param_1[0xe] = *param_1;
  puVar7 = (undefined8 *)(param_1 + 2);
  if ((undefined8 *)(param_1 + 0x10) != puVar7) {
    FUN_180006470(param_1 + 0x10,puVar7,0,0xffffffffffffffff);
  }
  param_1[0x18] = param_1[10];
  param_1[0x19] = param_1[0xb];
  param_1[0x1a] = param_1[0xc];
  cVar1 = *(char *)(param_1 + 0x26);
  do {
    if (cVar1 != '\0') {
LAB_1801d8551:
      *param_1 = 1;
      *(undefined8 *)(param_1 + 6) = 0;
      if (0xf < *(ulonglong *)(param_1 + 8)) {
        puVar7 = (undefined8 *)*puVar7;
      }
      *(undefined1 *)puVar7 = 0;
      param_1[10] = param_1[0x27];
      param_1[0xb] = param_1[0x28];
      param_1[0xc] = param_1[0x28];
      return 0;
    }
    FUN_1801d6ea0(param_1);
    iVar2 = FUN_1801d8ed0(param_1);
    if (iVar2 == 0) {
      cVar1 = *(char *)(param_1 + 0x20);
      while ((cVar1 != '\0' && (*(char *)(param_1 + 0x20) != '\n'))) {
        if (*(char *)(param_1 + 0x20) == '\t') {
          uVar3 = param_1[0x28] & 0x80000007;
          if ((int)uVar3 < 0) {
            uVar3 = (uVar3 - 1 | 0xfffffff8) + 1;
          }
          param_1[0x28] = (param_1[0x28] - uVar3) + 8;
        }
        else {
          param_1[0x28] = param_1[0x28] + 1;
        }
        param_1[0x25] = param_1[0x25] + 1;
        if ((int)param_1[0x25] < (int)param_1[0x24]) {
          *(undefined1 *)(param_1 + 0x20) =
               *(undefined1 *)((longlong)(int)param_1[0x25] + *(longlong *)(param_1 + 0x22));
        }
        else {
          FUN_1801d8cb0(param_1);
        }
        cVar1 = *(char *)(param_1 + 0x20);
      }
      if (*(char *)(param_1 + 0x20) == '\n') {
        FUN_1801d85a0(param_1);
      }
    }
    else {
      if (iVar2 != 1) {
        if (iVar2 == 2) {
          return 1;
        }
        if (*(char *)(param_1 + 0x26) == '\0') {
          if (((byte)(*(char *)(param_1 + 0x20) - 1U) < 0x1f) || (*(char *)(param_1 + 0x20) == '\0')
             ) {
            local_18 = 0xf;
            local_20 = 0;
            local_30 = 0;
            FUN_180006300(&local_30,"Invalid control characters encountered in text.",0x2f);
            (**(code **)(**(longlong **)(param_1 + 0x1e) + 8))();
            if (0xf < local_18) {
              operator_delete((void *)CONCAT71(uStack_2f,local_30));
            }
            if (*(char *)(param_1 + 0x20) == '\n') {
              param_1[0x27] = param_1[0x27] + 1;
              param_1[0x28] = 0;
            }
            else if (*(char *)(param_1 + 0x20) == '\t') {
              uVar3 = param_1[0x28] & 0x80000007;
              if ((int)uVar3 < 0) {
                uVar3 = (uVar3 - 1 | 0xfffffff8) + 1;
              }
              param_1[0x28] = (param_1[0x28] - uVar3) + 8;
            }
            else {
              param_1[0x28] = param_1[0x28] + 1;
            }
            param_1[0x25] = param_1[0x25] + 1;
            iVar2 = param_1[0x25];
            if (iVar2 < (int)param_1[0x24]) goto LAB_1801d827d;
LAB_1801d81f1:
            FUN_1801d8cb0(param_1);
            do {
              cVar1 = *(char *)(param_1 + 0x20);
              if ((byte)(cVar1 - 1U) < 0x1f) {
                if (cVar1 == '\n') {
                  param_1[0x27] = param_1[0x27] + 1;
                  param_1[0x28] = 0;
                }
                else {
                  if (cVar1 != '\t') goto LAB_1801d825e;
                  uVar3 = param_1[0x28] & 0x80000007;
                  if ((int)uVar3 < 0) {
                    uVar3 = (uVar3 - 1 | 0xfffffff8) + 1;
                  }
                  param_1[0x28] = (param_1[0x28] - uVar3) + 8;
                }
              }
              else {
                if (*(char *)(param_1 + 0x26) != '\0') goto LAB_1801d8551;
                if (cVar1 != '\0') goto LAB_1801d8335;
LAB_1801d825e:
                param_1[0x28] = param_1[0x28] + 1;
              }
              param_1[0x25] = param_1[0x25] + 1;
              iVar2 = param_1[0x25];
              if ((int)param_1[0x24] <= iVar2) goto LAB_1801d81f1;
LAB_1801d827d:
              *(undefined1 *)(param_1 + 0x20) =
                   *(undefined1 *)((longlong)iVar2 + *(longlong *)(param_1 + 0x22));
            } while( true );
          }
          *param_1 = 0;
          *(undefined8 *)(param_1 + 6) = 0;
          puVar5 = puVar7;
          if (0xf < *(ulonglong *)(param_1 + 8)) {
            puVar5 = (undefined8 *)*puVar7;
          }
          *(undefined1 *)puVar5 = 0;
          param_1[10] = param_1[0x27];
          param_1[0xb] = param_1[0x28];
          *(undefined8 **)(param_1 + 0x2a) = puVar7;
          param_1[0x2c] = param_1[0x25];
          cVar1 = *(char *)(param_1 + 0x20);
          if (((byte)(cVar1 + 0xbfU) < 0x3a) &&
             ((0x3ffffff43ffffffU >> ((longlong)(char)(cVar1 + 0xbfU) & 0x3fU) & 1) != 0)) {
            FUN_1801d85a0(param_1);
            FUN_1801d6c70(param_1);
            *param_1 = 2;
          }
          else if (cVar1 == '0') {
            FUN_1801d85a0(param_1);
            uVar4 = FUN_1801d7650(param_1,1,0);
            *param_1 = uVar4;
          }
          else {
            if (cVar1 == '.') {
              FUN_1801d85a0(param_1);
              if ((byte)(*(char *)(param_1 + 0x20) - 0x30U) < 10) {
                FUN_1801d85a0(param_1);
                if (((param_1[0xe] == 2) && (param_1[10] == param_1[0x18])) &&
                   (param_1[0xb] == param_1[0x1a])) {
                  local_18 = 0xf;
                  local_20 = 0;
                  local_30 = 0;
                  FUN_180006300(&local_30,"Need space between identifier and decimal point.",0x30);
                  (**(code **)(**(longlong **)(param_1 + 0x1e) + 8))
                            (*(longlong **)(param_1 + 0x1e),param_1[0x27],param_1[0x28] + -2,
                             &local_30);
                  if (0xf < local_18) {
                    operator_delete((void *)CONCAT71(uStack_2f,local_30));
                  }
                }
                uVar4 = FUN_1801d7650(param_1,0,1);
                *param_1 = uVar4;
                goto LAB_1801d8545;
              }
            }
            else {
              if ((byte)(cVar1 - 0x30U) < 10) {
                FUN_1801d85a0(param_1);
                uVar4 = FUN_1801d7650(param_1,0,0);
                *param_1 = uVar4;
                goto LAB_1801d8545;
              }
              if (cVar1 == '\"') {
                FUN_1801d85a0(param_1);
                FUN_1801d78f0(param_1,0x22);
                *param_1 = 5;
                goto LAB_1801d8545;
              }
              if (cVar1 == '\'') {
                FUN_1801d85a0(param_1);
                FUN_1801d78f0(param_1,0x27);
                *param_1 = 5;
                goto LAB_1801d8545;
              }
              if (cVar1 < '\0') {
                uVar6 = FUN_1801d9ac0(&local_30,"Interpreting non ascii codepoint %d.",cVar1);
                (**(code **)(**(longlong **)(param_1 + 0x1e) + 8))
                          (*(longlong **)(param_1 + 0x1e),param_1[0x27],param_1[0x28],uVar6);
                if (0xf < local_18) {
                  operator_delete((void *)CONCAT71(uStack_2f,local_30));
                }
              }
              FUN_1801d85a0(param_1);
            }
            *param_1 = 6;
          }
LAB_1801d8545:
          FUN_1801d7de0(param_1);
          return 1;
        }
        goto LAB_1801d8551;
      }
      FUN_1801d72c0(param_1,0);
    }
LAB_1801d8335:
    cVar1 = *(char *)(param_1 + 0x26);
  } while( true );
}

