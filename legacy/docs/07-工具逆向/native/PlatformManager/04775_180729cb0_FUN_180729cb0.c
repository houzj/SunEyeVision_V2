
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180729cb0(undefined4 *param_1)

{
  char cVar1;
  int iVar2;
  uint uVar3;
  undefined4 uVar4;
  undefined8 *puVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  undefined1 auStack_58 [32];
  undefined8 uStack_38;
  undefined1 uStack_30;
  undefined7 uStack_2f;
  undefined8 uStack_20;
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_38 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  param_1[0xe] = *param_1;
  puVar7 = (undefined8 *)(param_1 + 2);
  if ((undefined8 *)(param_1 + 0x10) != puVar7) {
    FUN_180577f30(param_1 + 0x10,puVar7,0,0xffffffffffffffff);
  }
  param_1[0x18] = param_1[10];
  param_1[0x19] = param_1[0xb];
  param_1[0x1a] = param_1[0xc];
  cVar1 = *(char *)(param_1 + 0x26);
  do {
    if (cVar1 != '\0') {
code_r0x00018072a181:
      *param_1 = 1;
      *(undefined8 *)(param_1 + 6) = 0;
      if (0xf < *(ulonglong *)(param_1 + 8)) {
        puVar7 = (undefined8 *)*puVar7;
      }
      *(undefined1 *)puVar7 = 0;
      param_1[10] = param_1[0x27];
      param_1[0xb] = param_1[0x28];
      param_1[0xc] = param_1[0x28];
code_r0x00018072a1af:
      FUN_180745b60(uStack_10 ^ (ulonglong)auStack_58);
      return;
    }
    FUN_180728ad0(param_1);
    iVar2 = FUN_18072ab00(param_1);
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
          FUN_18072a8e0(param_1);
        }
        cVar1 = *(char *)(param_1 + 0x20);
      }
      if (*(char *)(param_1 + 0x20) == '\n') {
        func_0x00018072a1d0(param_1);
      }
    }
    else {
      if (iVar2 != 1) {
        if (iVar2 == 2) goto code_r0x00018072a1af;
        if (*(char *)(param_1 + 0x26) == '\0') {
          if (((byte)(*(char *)(param_1 + 0x20) - 1U) < 0x1f) || (*(char *)(param_1 + 0x20) == '\0')
             ) {
            uStack_18 = 0xf;
            uStack_20 = 0;
            uStack_30 = 0;
            FUN_180577de0(&uStack_30,&UNK_180770f48,0x2f);
            (**(code **)(**(longlong **)(param_1 + 0x1e) + 8))();
            if (0xf < uStack_18) {
              func_0x000180745cac(CONCAT71(uStack_2f,uStack_30));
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
            if (iVar2 < (int)param_1[0x24]) goto code_r0x000180729ead;
code_r0x000180729e21:
            FUN_18072a8e0(param_1);
            do {
              cVar1 = *(char *)(param_1 + 0x20);
              if ((byte)(cVar1 - 1U) < 0x1f) {
                if (cVar1 == '\n') {
                  param_1[0x27] = param_1[0x27] + 1;
                  param_1[0x28] = 0;
                }
                else {
                  if (cVar1 != '\t') goto code_r0x000180729e8e;
                  uVar3 = param_1[0x28] & 0x80000007;
                  if ((int)uVar3 < 0) {
                    uVar3 = (uVar3 - 1 | 0xfffffff8) + 1;
                  }
                  param_1[0x28] = (param_1[0x28] - uVar3) + 8;
                }
              }
              else {
                if (*(char *)(param_1 + 0x26) != '\0') goto code_r0x00018072a181;
                if (cVar1 != '\0') goto code_r0x000180729f65;
code_r0x000180729e8e:
                param_1[0x28] = param_1[0x28] + 1;
              }
              param_1[0x25] = param_1[0x25] + 1;
              iVar2 = param_1[0x25];
              if ((int)param_1[0x24] <= iVar2) goto code_r0x000180729e21;
code_r0x000180729ead:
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
            func_0x00018072a1d0(param_1);
            FUN_1807288a0(param_1);
            *param_1 = 2;
          }
          else if (cVar1 == '0') {
            func_0x00018072a1d0(param_1);
            uVar4 = FUN_180729280(param_1,1,0);
            *param_1 = uVar4;
          }
          else if (cVar1 == '.') {
            func_0x00018072a1d0(param_1);
            if ((byte)(*(char *)(param_1 + 0x20) - 0x30U) < 10) {
              func_0x00018072a1d0(param_1);
              if (((param_1[0xe] == 2) && (param_1[10] == param_1[0x18])) &&
                 (param_1[0xb] == param_1[0x1a])) {
                uStack_18 = 0xf;
                uStack_20 = 0;
                uStack_30 = 0;
                FUN_180577de0(&uStack_30,&UNK_180770f78,0x30);
                (**(code **)(**(longlong **)(param_1 + 0x1e) + 8))
                          (*(longlong **)(param_1 + 0x1e),param_1[0x27],param_1[0x28] + -2,
                           &uStack_30);
                if (0xf < uStack_18) {
                  func_0x000180745cac(CONCAT71(uStack_2f,uStack_30));
                }
              }
              uVar4 = FUN_180729280(param_1,0,1);
              *param_1 = uVar4;
            }
            else {
code_r0x00018072a16f:
              *param_1 = 6;
            }
          }
          else if ((byte)(cVar1 - 0x30U) < 10) {
            func_0x00018072a1d0(param_1);
            uVar4 = FUN_180729280(param_1,0,0);
            *param_1 = uVar4;
          }
          else if (cVar1 == '\"') {
            func_0x00018072a1d0(param_1);
            FUN_180729520(param_1,0x22);
            *param_1 = 5;
          }
          else {
            if (cVar1 != '\'') {
              if (cVar1 < '\0') {
                uVar6 = FUN_18072b6f0(&uStack_30,&UNK_180770fb0,cVar1);
                (**(code **)(**(longlong **)(param_1 + 0x1e) + 8))
                          (*(longlong **)(param_1 + 0x1e),param_1[0x27],param_1[0x28],uVar6);
                if (0xf < uStack_18) {
                  func_0x000180745cac(CONCAT71(uStack_2f,uStack_30));
                }
              }
              func_0x00018072a1d0(param_1);
              goto code_r0x00018072a16f;
            }
            func_0x00018072a1d0(param_1);
            FUN_180729520(param_1,0x27);
            *param_1 = 5;
          }
          FUN_180729a10(param_1);
          goto code_r0x00018072a1af;
        }
        goto code_r0x00018072a181;
      }
      FUN_180728ef0(param_1,0);
    }
code_r0x000180729f65:
    cVar1 = *(char *)(param_1 + 0x26);
  } while( true );
}

