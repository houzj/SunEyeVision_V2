
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_180187cd0(int param_1,longlong *param_2,longlong *param_3)

{
  longlong lVar1;
  longlong lVar2;
  code *pcVar3;
  int iVar4;
  longlong *plVar5;
  undefined1 *puVar6;
  undefined8 uVar7;
  void **_Src;
  undefined1 *puVar8;
  int iVar9;
  ulonglong uVar10;
  undefined1 *puVar11;
  int iVar12;
  uint uVar13;
  undefined1 *puVar14;
  ulonglong uVar15;
  bool bVar16;
  undefined1 auStack_148 [32];
  undefined1 *local_128;
  uint local_118;
  longlong *local_110;
  int local_108;
  undefined1 *local_100;
  longlong lStack_f8;
  undefined8 local_f0;
  longlong *local_e8;
  undefined8 local_e0;
  undefined1 local_d8;
  undefined7 uStack_d7;
  undefined1 *local_c8;
  undefined1 *local_c0;
  undefined1 local_b8;
  undefined7 uStack_b7;
  ulonglong local_a8;
  ulonglong local_a0;
  void *local_98 [2];
  void *local_88;
  void *local_80;
  int local_78;
  undefined4 uStack_74;
  ulonglong local_60;
  ulonglong local_48;
  
  local_e0 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_148;
  local_110 = param_3;
  local_108 = param_1;
  FUN_180190230(param_3);
  plVar5 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
  local_100 = (undefined1 *)0x0;
  lStack_f8 = 0;
  local_f0 = 0;
  local_e8 = plVar5;
  (**(code **)(*plVar5 + 0x78))(plVar5,param_2,&local_100);
  uVar10 = 0;
  local_118 = 0;
  puVar8 = local_100;
  uVar15 = uVar10;
  if (lStack_f8 - (longlong)local_100 >> 3 != 0) {
    do {
      iVar4 = 1;
      bVar16 = *(int *)(*(longlong *)(puVar8 + uVar15) + 0x40) == 3;
      uVar13 = (uint)uVar10;
      if (bVar16) {
        iVar4 = (**(code **)(*plVar5 + 0x28))(plVar5,param_2,*(longlong *)(puVar8 + uVar15));
        puVar8 = local_100;
        uVar13 = local_118;
      }
      iVar9 = 0;
      if (0 < iVar4) {
        do {
          local_c0 = (undefined1 *)0xf;
          local_c8 = (undefined1 *)0x0;
          local_d8 = 0;
          if (*(int *)(&DAT_18020a030 +
                      (longlong)*(int *)(*(longlong *)(puVar8 + uVar15) + 0x3c) * 4) == 10) {
            local_a0 = 0xf;
            local_a8 = 0;
            local_b8 = 0;
            FUN_1801cdf80(&local_78);
            local_78 = param_1 + 1;
            iVar12 = -1;
            if (bVar16) {
              iVar12 = iVar9;
            }
            local_128 = &local_b8;
            FUN_1801d3a60(&local_78,param_2,*(undefined8 *)(local_100 + uVar15),iVar12);
            FUN_18001f5e0(&local_d8,&DAT_18020ca88,2);
            uVar10 = 0xffffffffffffffff;
            if (local_a8 != 0xffffffffffffffff) {
              uVar10 = local_a8;
            }
            if (-(longlong)local_c8 - 1U <= uVar10) {
              puVar8 = local_c8;
              std::_Xlength_error("string too long");
              goto LAB_1801881ad;
            }
            if (uVar10 != 0) {
              puVar8 = local_c8 + uVar10;
              if (puVar8 == (undefined1 *)0xffffffffffffffff) {
                std::_Xlength_error("string too long");
                pcVar3 = (code *)swi(3);
                uVar15 = (*pcVar3)();
                return uVar15;
              }
              if (local_c0 < puVar8) {
                FUN_180006770(&local_d8,puVar8,local_c8);
LAB_180187ec3:
                param_3 = local_110;
                if (puVar8 == (undefined1 *)0x0) goto LAB_180187f29;
              }
              else if (puVar8 == (undefined1 *)0x0) {
                puVar6 = &local_d8;
                if ((undefined1 *)0xf < local_c0) {
                  puVar6 = (undefined1 *)CONCAT71(uStack_d7,local_d8);
                }
                local_c8 = puVar8;
                *puVar6 = 0;
                goto LAB_180187ec3;
              }
              puVar6 = &local_b8;
              if (0xf < local_a0) {
                puVar6 = (undefined1 *)CONCAT71(uStack_b7,local_b8);
              }
              puVar11 = (undefined1 *)CONCAT71(uStack_d7,local_d8);
              puVar14 = &local_d8;
              if ((undefined1 *)0xf < local_c0) {
                puVar14 = puVar11;
              }
              if (uVar10 != 0) {
                memcpy(puVar14 + (longlong)local_c8,puVar6,uVar10);
                puVar11 = (undefined1 *)CONCAT71(uStack_d7,local_d8);
              }
              puVar6 = &local_d8;
              if ((undefined1 *)0xf < local_c0) {
                puVar6 = puVar11;
              }
              local_c8 = puVar8;
              puVar6[(longlong)puVar8] = 0;
              param_3 = local_110;
            }
LAB_180187f29:
            param_1 = local_108;
            FUN_18003b480(&local_d8,(longlong)(local_108 * 2),0x20);
            FUN_18001f5e0(&local_d8,&DAT_18020ca8c,1);
            FUN_1801ce0c0(&local_78);
            if (0xf < local_a0) {
              operator_delete((void *)CONCAT71(uStack_b7,local_b8));
            }
          }
          else {
            iVar12 = -1;
            if (bVar16) {
              iVar12 = iVar9;
            }
            FUN_1801d3bd0(param_2,*(longlong *)(puVar8 + uVar15),iVar12,&local_d8);
          }
          local_80 = (void *)0xf;
          local_88 = (void *)0x0;
          local_98[0] = (void *)((ulonglong)local_98[0] & 0xffffffffffffff00);
          plVar5 = *(longlong **)(local_100 + uVar15);
          if (*(char *)((longlong)plVar5 + 0x44) == '\0') {
            if (local_98 != (void **)*plVar5) {
              FUN_180006470(local_98,(void **)*plVar5,0);
            }
          }
          else {
            uVar7 = FUN_18016e4c0(&local_78,&DAT_18020ca94,plVar5[1]);
            _Src = (void **)FUN_18001f730(&local_b8,uVar7,&DAT_18020ca90);
            if (local_98 != _Src) {
              if ((void *)0xf < local_80) {
                operator_delete(local_98[0]);
              }
              local_80 = (void *)0xf;
              local_88 = (void *)0x0;
              local_98[0] = (void *)((ulonglong)local_98[0] & 0xffffffffffffff00);
              if (_Src[3] < (void *)0x10) {
                if ((longlong)_Src[2] + 1U != 0) {
                  memmove(local_98,_Src,(longlong)_Src[2] + 1U);
                }
              }
              else {
                local_98[0] = *_Src;
                *_Src = (void *)0x0;
              }
              local_88 = _Src[2];
              local_80 = _Src[3];
              _Src[3] = (void *)0xf;
              _Src[2] = (void *)0x0;
              *(undefined1 *)_Src = 0;
            }
            if (0xf < local_a0) {
              operator_delete((void *)CONCAT71(uStack_b7,local_b8));
            }
            local_a0 = 0xf;
            local_a8 = 0;
            local_b8 = 0;
            param_3 = local_110;
            if (0xf < local_60) {
              operator_delete((void *)CONCAT44(uStack_74,local_78));
              param_3 = local_110;
            }
          }
          uVar7 = FUN_180108270(&local_78,local_98,&DAT_180230508);
          uVar7 = FUN_18016e480(&local_b8,uVar7);
          FUN_1801927f0(param_3,uVar7);
          if (0xf < local_a0) {
            operator_delete((void *)CONCAT71(uStack_b7,local_b8));
          }
          local_a0 = 0xf;
          local_a8 = 0;
          local_b8 = 0;
          if (0xf < local_60) {
            operator_delete((void *)CONCAT44(uStack_74,local_78));
          }
          if ((void *)0xf < local_80) {
            operator_delete(local_98[0]);
          }
          local_80 = (void *)0xf;
          local_88 = (void *)0x0;
          local_98[0] = (void *)((ulonglong)local_98[0] & 0xffffffffffffff00);
          if ((undefined1 *)0xf < local_c0) {
            operator_delete((void *)CONCAT71(uStack_d7,local_d8));
          }
          iVar9 = iVar9 + 1;
          puVar8 = local_100;
          uVar13 = local_118;
        } while (iVar9 < iVar4);
      }
      local_118 = uVar13 + 1;
      uVar10 = (ulonglong)local_118;
      uVar15 = uVar15 + 8;
      plVar5 = local_e8;
    } while ((ulonglong)(longlong)(int)local_118 < (ulonglong)(lStack_f8 - (longlong)puVar8 >> 3));
  }
LAB_1801881ad:
  lVar1 = param_3[1];
  lVar2 = *param_3;
  if (puVar8 != (undefined1 *)0x0) {
    operator_delete(puVar8);
  }
  return (ulonglong)(lVar2 != lVar1);
}

