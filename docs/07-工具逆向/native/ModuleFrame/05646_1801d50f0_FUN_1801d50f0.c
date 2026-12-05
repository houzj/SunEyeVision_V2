
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1801d50f0(longlong param_1)

{
  longlong lVar1;
  ulonglong uVar2;
  char cVar3;
  uint uVar4;
  uint uVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  char *pcVar8;
  size_t sVar9;
  undefined8 uVar10;
  ulonglong uVar11;
  char *pcVar12;
  undefined1 *puVar13;
  char *pcVar14;
  ulonglong uVar15;
  bool bVar16;
  undefined1 auStack_98 [32];
  uint local_78;
  longlong local_70;
  undefined8 *local_68;
  uint local_60;
  undefined8 local_58;
  char local_50;
  undefined7 uStack_4f;
  ulonglong local_40;
  ulonglong local_38;
  undefined1 local_30;
  undefined7 uStack_2f;
  ulonglong local_20;
  ulonglong local_18;
  ulonglong local_10;
  
  local_58 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  uVar4 = 0;
  local_78 = 0;
  local_60 = 0;
  local_70 = param_1;
  if (*(int *)(param_1 + 0x28) == 5) {
    do {
      FUN_1801d8080(param_1 + 0x28);
    } while (*(int *)(param_1 + 0x28) == 5);
LAB_1801d5771:
    uVar10 = 1;
  }
  else {
    local_38 = 0xf;
    local_40 = 0;
    local_50 = '\0';
    FUN_180006300(&local_50,&DAT_18022ed60,1);
    uVar2 = local_40;
    puVar6 = (undefined8 *)(param_1 + 0x30);
    pcVar14 = &local_50;
    if (0xf < local_38) {
      pcVar14 = (char *)CONCAT71(uStack_4f,local_50);
    }
    uVar11 = *(ulonglong *)(param_1 + 0x40);
    puVar7 = puVar6;
    if (0xf < *(ulonglong *)(param_1 + 0x48)) {
      puVar7 = (undefined8 *)*puVar6;
    }
    uVar15 = local_40;
    if (uVar11 < local_40) {
      uVar15 = uVar11;
    }
    local_68 = puVar6;
    if (uVar15 != 0) {
      uVar4 = memcmp(puVar7,pcVar14,uVar15);
      uVar11 = *(ulonglong *)(param_1 + 0x40);
    }
    if (uVar4 == 0) {
      if (uVar11 < uVar2) {
        uVar4 = 0xffffffff;
      }
      else {
        uVar4 = (uint)(uVar11 != uVar2);
      }
    }
    if (uVar4 == 0) {
      FUN_1801d8080(local_70 + 0x28);
    }
    if (0xf < local_38) {
      operator_delete((void *)CONCAT71(uStack_4f,local_50));
    }
    uVar5 = 0;
    if (uVar4 == 0) {
      do {
        local_18 = 0xf;
        local_20 = 0;
        local_30 = 0;
        FUN_180006300(&local_30,&DAT_180217868,1);
        uVar2 = local_20;
        local_78 = local_78 | 1;
        puVar13 = &local_30;
        if (0xf < local_18) {
          puVar13 = (undefined1 *)CONCAT71(uStack_2f,local_30);
        }
        uVar11 = puVar6[2];
        if (0xf < (ulonglong)puVar6[3]) {
          puVar6 = (undefined8 *)*puVar6;
        }
        uVar15 = local_20;
        if (uVar11 < local_20) {
          uVar15 = uVar11;
        }
        uVar4 = uVar5;
        local_60 = local_78;
        if (uVar15 != 0) {
          uVar4 = memcmp(puVar6,puVar13,uVar15);
        }
        if (uVar4 == 0) {
          if (uVar11 < uVar2) {
            uVar4 = 0xffffffff;
          }
          else {
            uVar4 = (uint)(uVar11 != uVar2);
          }
        }
        if (uVar4 == 0) {
LAB_1801d533c:
          bVar16 = false;
        }
        else {
          local_38 = 0xf;
          local_40 = 0;
          local_50 = '\0';
          FUN_180006300(&local_50,&DAT_18022fb78,1);
          uVar2 = local_40;
          local_78 = local_78 | 2;
          pcVar14 = &local_50;
          if (0xf < local_38) {
            pcVar14 = (char *)CONCAT71(uStack_4f,local_50);
          }
          uVar11 = local_68[2];
          puVar6 = local_68;
          if (0xf < (ulonglong)local_68[3]) {
            puVar6 = (undefined8 *)*local_68;
          }
          uVar15 = local_40;
          if (uVar11 < local_40) {
            uVar15 = uVar11;
          }
          uVar4 = uVar5;
          if (uVar15 != 0) {
            uVar4 = memcmp(puVar6,pcVar14,uVar15);
          }
          if (uVar4 == 0) {
            if (uVar11 < uVar2) {
              uVar4 = 0xffffffff;
            }
            else {
              uVar4 = (uint)(uVar11 != uVar2);
            }
          }
          if (uVar4 == 0) goto LAB_1801d533c;
          bVar16 = true;
        }
        if ((local_78 & 2) != 0) {
          local_78 = local_78 & 0xfffffffd;
          if (0xf < local_38) {
            operator_delete((void *)CONCAT71(uStack_4f,local_50));
          }
          local_38 = 0xf;
          local_40 = 0;
          local_50 = '\0';
        }
        if (((local_78 & 1) != 0) && (local_78 = local_78 & 0xfffffffe, 0xf < local_18)) {
          operator_delete((void *)CONCAT71(uStack_2f,local_30));
        }
        if (bVar16) {
          cVar3 = FUN_1801d50f0();
        }
        else {
          cVar3 = FUN_1801d4ea0(local_70);
        }
        if (cVar3 == '\0') break;
        local_18 = 0xf;
        local_20 = 0;
        local_30 = 0;
        FUN_180006300(&local_30,&DAT_18020cb94,1);
        uVar2 = local_20;
        puVar13 = &local_30;
        if (0xf < local_18) {
          puVar13 = (undefined1 *)CONCAT71(uStack_2f,local_30);
        }
        uVar11 = local_68[2];
        puVar6 = local_68;
        if (0xf < (ulonglong)local_68[3]) {
          puVar6 = (undefined8 *)*local_68;
        }
        uVar15 = local_20;
        if (uVar11 < local_20) {
          uVar15 = uVar11;
        }
        uVar4 = uVar5;
        if (uVar15 != 0) {
          uVar4 = memcmp(puVar6,puVar13,uVar15);
        }
        lVar1 = local_70;
        if (uVar4 == 0) {
          if (uVar11 < uVar2) {
            uVar4 = 0xffffffff;
          }
          else {
            uVar4 = (uint)(uVar11 != uVar2);
          }
        }
        bVar16 = uVar4 == 0;
        if (bVar16) {
          FUN_1801d8080(local_70 + 0x28);
        }
        if (0xf < local_18) {
          operator_delete((void *)CONCAT71(uStack_2f,local_30));
        }
        if (bVar16) goto LAB_1801d5771;
        local_18 = 0xf;
        local_20 = 0;
        local_30 = bVar16;
        FUN_180006300(&local_30,&DAT_18022549c,1);
        cVar3 = FUN_1801ce6e0(lVar1,&local_30);
        if (0xf < local_18) {
          operator_delete((void *)CONCAT71(uStack_2f,local_30));
        }
        puVar6 = local_68;
      } while (cVar3 != '\0');
    }
    else {
      local_18 = 0xf;
      local_20 = 0;
      local_30 = 0;
      FUN_180006300(&local_30,&DAT_180204bc0,1);
      uVar2 = local_20;
      puVar13 = &local_30;
      if (0xf < local_18) {
        puVar13 = (undefined1 *)CONCAT71(uStack_2f,local_30);
      }
      uVar11 = *(ulonglong *)(param_1 + 0x40);
      puVar7 = puVar6;
      if (0xf < *(ulonglong *)(param_1 + 0x48)) {
        puVar7 = (undefined8 *)*puVar6;
      }
      uVar15 = local_20;
      if (uVar11 < local_20) {
        uVar15 = uVar11;
      }
      uVar4 = uVar5;
      if (uVar15 != 0) {
        uVar4 = memcmp(puVar7,puVar13,uVar15);
        uVar11 = *(ulonglong *)(param_1 + 0x40);
      }
      if (uVar4 == 0) {
        if (uVar11 < uVar2) {
          uVar4 = 0xffffffff;
        }
        else {
          uVar4 = (uint)(uVar11 != uVar2);
        }
      }
      if (uVar4 == 0) {
        FUN_1801d8080(local_70 + 0x28);
      }
      if (0xf < local_18) {
        operator_delete((void *)CONCAT71(uStack_2f,local_30));
      }
      if (*(int *)(local_70 + 0x28) - 2U < 3) {
        if ((uVar4 == 0) && (*(int *)(local_70 + 0x28) == 2)) {
          local_38 = 0xf;
          local_40 = 0;
          local_50 = '\0';
          FUN_180006470(&local_50,puVar6,0,0xffffffffffffffff);
          pcVar14 = (char *)CONCAT71(uStack_4f,local_50);
          pcVar12 = &local_50;
          if (0xf < local_38) {
            pcVar12 = pcVar14;
          }
          pcVar12 = pcVar12 + local_40;
          pcVar8 = &local_50;
          if (0xf < local_38) {
            pcVar8 = pcVar14;
          }
          if (pcVar8 != pcVar12) {
            do {
              if ((byte)(*pcVar8 + 0xbfU) < 0x1a) {
                *pcVar8 = *pcVar8 + ' ';
              }
              pcVar8 = pcVar8 + 1;
            } while (pcVar8 != pcVar12);
            pcVar14 = (char *)CONCAT71(uStack_4f,local_50);
          }
          uVar11 = local_38;
          uVar2 = local_40;
          pcVar12 = &local_50;
          if (0xf < local_38) {
            pcVar12 = pcVar14;
          }
          sVar9 = 3;
          if (local_40 < 3) {
            sVar9 = local_40;
          }
          uVar4 = uVar5;
          if (sVar9 != 0) {
            uVar4 = memcmp(pcVar12,&DAT_18021cdbc,sVar9);
            pcVar14 = (char *)CONCAT71(uStack_4f,local_50);
          }
          if (uVar4 == 0) {
            if (uVar2 < 3) {
              uVar4 = 0xffffffff;
            }
            else {
              uVar4 = (uint)(uVar2 != 3);
            }
          }
          if (uVar4 != 0) {
            pcVar12 = &local_50;
            if (0xf < uVar11) {
              pcVar12 = pcVar14;
            }
            sVar9 = 8;
            if (uVar2 < 8) {
              sVar9 = uVar2;
            }
            uVar4 = uVar5;
            if (sVar9 != 0) {
              uVar4 = memcmp(pcVar12,"infinity",sVar9);
              pcVar14 = (char *)CONCAT71(uStack_4f,local_50);
            }
            if (uVar4 == 0) {
              if (uVar2 < 8) {
                uVar4 = 0xffffffff;
              }
              else {
                uVar4 = (uint)(uVar2 != 8);
              }
            }
            if (uVar4 != 0) {
              pcVar12 = &local_50;
              if (0xf < uVar11) {
                pcVar12 = pcVar14;
              }
              sVar9 = 3;
              if (uVar2 < 3) {
                sVar9 = uVar2;
              }
              if (sVar9 != 0) {
                uVar5 = memcmp(pcVar12,&DAT_18021cdb4,sVar9);
                pcVar14 = (char *)CONCAT71(uStack_4f,local_50);
              }
              if (uVar5 == 0) {
                if (uVar2 < 3) {
                  uVar5 = 0xffffffff;
                }
                else {
                  uVar5 = (uint)(uVar2 != 3);
                }
              }
              if (uVar5 != 0) {
                uVar10 = FUN_18016e4c0(&local_30,"Invalid float number: ",&local_50);
                FUN_1801d4640(local_70,*(undefined4 *)(local_70 + 0x50),
                              *(undefined4 *)(local_70 + 0x54),uVar10);
                if (0xf < local_18) {
                  operator_delete((void *)CONCAT71(uStack_2f,local_30));
                }
                if (0xf < local_38) {
                  operator_delete((void *)CONCAT71(uStack_4f,local_50));
                }
                goto LAB_1801d574f;
              }
            }
          }
          if (0xf < uVar11) {
            operator_delete(pcVar14);
          }
        }
        FUN_1801d8080(local_70 + 0x28);
        goto LAB_1801d5771;
      }
    }
LAB_1801d574f:
    uVar10 = 0;
  }
  return uVar10;
}

