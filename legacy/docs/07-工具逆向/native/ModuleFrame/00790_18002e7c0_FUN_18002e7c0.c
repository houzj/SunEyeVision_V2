
longlong FUN_18002e7c0(longlong param_1)

{
  ulonglong uVar1;
  short sVar2;
  int iVar3;
  int iVar4;
  int iVar5;
  longlong lVar6;
  longlong lVar7;
  longlong lVar8;
  longlong lVar9;
  ulonglong uVar10;
  longlong lVar11;
  ulonglong uVar12;
  ulonglong uVar13;
  longlong lVar14;
  longlong lVar15;
  longlong local_res8;
  ulonglong local_res18;
  longlong local_res20;
  ulonglong local_68;
  
  lVar6 = FUN_1800277e0(param_1 + 1000);
  lVar11 = *(longlong *)(param_1 + 0x678) - *(longlong *)(param_1 + 0x670);
  lVar7 = lVar11 * 0x7878787878787879;
  lVar11 = lVar11 / 0x220;
  if (lVar11 != 0) {
    lVar15 = 0;
    do {
      lVar7 = (**(code **)(*(longlong *)(*(longlong *)(param_1 + 0x670) + lVar15) + 0x20))();
      lVar8 = (**(code **)(*(longlong *)(*(longlong *)(param_1 + 0x670) + 0x60 + lVar15) + 0x20))();
      local_res8 = (**(code **)(*(longlong *)(*(longlong *)(param_1 + 0x670) + 0xe8 + lVar15) + 0x20
                               ))();
      local_68 = 0;
      local_res8 = lVar6 + lVar7 + lVar8 + local_res8;
      uVar1 = (*(longlong *)(lVar15 + 0x158 + *(longlong *)(param_1 + 0x670)) -
              *(longlong *)(lVar15 + 0x150 + *(longlong *)(param_1 + 0x670))) / 0xa0;
      if (uVar1 != 0) {
        lVar6 = 0;
        do {
          iVar5 = 0;
          lVar7 = *(longlong *)(lVar15 + 0x150 + *(longlong *)(param_1 + 0x670));
          lVar7 = *(longlong *)(lVar7 + 8 + lVar6) - *(longlong *)(lVar7 + lVar6);
          lVar7 = lVar7 / 6 + (lVar7 >> 0x3f);
          uVar10 = (lVar7 >> 4) - (lVar7 >> 0x3f);
          if (uVar10 != 0) {
            lVar7 = 0;
            uVar12 = uVar10;
            do {
              lVar8 = (**(code **)(*(longlong *)
                                    (*(longlong *)
                                      (*(longlong *)
                                        (lVar15 + 0x150 + *(longlong *)(param_1 + 0x670)) + lVar6) +
                                    lVar7) + 0x20))();
              local_res8 = local_res8 + lVar8;
              iVar3 = (**(code **)(*(longlong *)
                                    (*(longlong *)
                                      (*(longlong *)
                                        (lVar15 + 0x150 + *(longlong *)(param_1 + 0x670)) + lVar6) +
                                    lVar7) + 0x20))();
              lVar7 = lVar7 + 0x60;
              iVar5 = iVar5 + iVar3;
              uVar12 = uVar12 - 1;
            } while (uVar12 != 0);
          }
          iVar3 = iVar5 + -0x14;
          lVar7 = *(longlong *)(lVar15 + 0x150 + *(longlong *)(param_1 + 0x670));
          uVar12 = (*(longlong *)(lVar7 + 0x20 + lVar6) - *(longlong *)(lVar7 + 0x18 + lVar6)) /
                   0x578;
          if (uVar12 != 0) {
            lVar7 = 0;
            uVar13 = uVar12;
            do {
              lVar8 = FUN_18002ca60(*(longlong *)
                                     (*(longlong *)(lVar15 + 0x150 + *(longlong *)(param_1 + 0x670))
                                      + 0x18 + lVar6) + lVar7);
              local_res8 = local_res8 + lVar8;
              iVar4 = FUN_18002ca60(*(longlong *)
                                     (*(longlong *)(lVar15 + 0x150 + *(longlong *)(param_1 + 0x670))
                                      + 0x18 + lVar6) + lVar7);
              lVar7 = lVar7 + 0x578;
              iVar5 = iVar5 + iVar4;
              uVar13 = uVar13 - 1;
            } while (uVar13 != 0);
          }
          *(longlong *)
           (*(longlong *)(lVar15 + 0xd0 + *(longlong *)(param_1 + 0x670)) + local_68 * 8) =
               local_res8;
          lVar7 = (**(code **)(*(longlong *)
                                (*(longlong *)(lVar15 + 0x150 + *(longlong *)(param_1 + 0x670)) +
                                 0x30 + lVar6) + 0x20))();
          uVar13 = 0;
          local_res8 = local_res8 + lVar7;
          local_res18 = 0;
          *(int *)(*(longlong *)(lVar15 + 0x150 + *(longlong *)(param_1 + 0x670)) + 0x80 + lVar6) =
               iVar5;
          if (uVar10 != 0) {
            local_res20 = 0;
            do {
              if (uVar13 < uVar12) {
                lVar7 = uVar13 * 0x578;
                do {
                  lVar8 = *(longlong *)(lVar15 + 0x150 + *(longlong *)(param_1 + 0x670));
                  lVar14 = *(longlong *)(lVar8 + lVar6);
                  sVar2 = FUN_18002cb30(*(longlong *)(lVar8 + 0x18 + lVar6) + lVar7);
                  lVar8 = *(longlong *)(lVar15 + 0x150 + *(longlong *)(param_1 + 0x670));
                  if (*(short *)(lVar14 + local_res20 + 0x50) <= sVar2) {
                    *(short *)(*(longlong *)(lVar8 + 0x88 + lVar6) + local_res18 * 2) = (short)iVar3
                    ;
                    break;
                  }
                  iVar5 = FUN_18002ca60(*(longlong *)(lVar8 + 0x18 + lVar6) + lVar7);
                  uVar13 = uVar13 + 1;
                  iVar3 = iVar3 + iVar5;
                  lVar7 = lVar7 + 0x578;
                } while (uVar13 < uVar12);
              }
              local_res18 = local_res18 + 1;
              local_res20 = local_res20 + 0x60;
              iVar3 = 0;
            } while (local_res18 < uVar10);
          }
          lVar6 = lVar6 + 0xa0;
          local_68 = local_68 + 1;
        } while (local_68 < uVar1);
      }
      lVar6 = *(longlong *)(param_1 + 0x670);
      lVar8 = 0;
      lVar7 = (*(longlong *)(lVar6 + 0x158 + lVar15) - *(longlong *)(lVar6 + 0x150 + lVar15)) / 0xa0
      ;
      if (lVar7 != 0) {
        lVar14 = 0;
        do {
          lVar9 = FUN_18002cf30(*(longlong *)(lVar6 + 0x150 + lVar15) + lVar14);
          lVar14 = lVar14 + 0xa0;
          lVar8 = lVar8 + lVar9;
          lVar7 = lVar7 + -1;
        } while (lVar7 != 0);
      }
      lVar6 = (**(code **)(*(longlong *)(*(longlong *)(param_1 + 0x670) + 0x168 + lVar15) + 0x20))()
      ;
      lVar7 = (**(code **)(*(longlong *)(*(longlong *)(param_1 + 0x670) + 0x1d0 + lVar15) + 0x20))()
      ;
      lVar15 = lVar15 + 0x220;
      lVar6 = local_res8 + lVar6 + lVar8 + lVar7;
      lVar11 = lVar11 + -1;
    } while (lVar11 != 0);
  }
  return lVar7;
}

