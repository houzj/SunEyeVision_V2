
undefined8 FUN_180028c30(longlong param_1)

{
  ulonglong *puVar1;
  ulonglong *puVar2;
  longlong lVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  byte bVar7;
  ulonglong uVar8;
  longlong lVar9;
  longlong lVar10;
  ulonglong local_res10;
  ulonglong local_res18;
  
  *(undefined8 *)(param_1 + 0x28) = 8;
  *(undefined8 *)(param_1 + 0x40) = *(undefined8 *)(param_1 + 0x38);
  uVar5 = 0x2020;
  local_res10 = 0x2020;
  local_res18 = 0;
  if (*(int *)(param_1 + 0x54) != 0) {
    do {
      lVar10 = *(longlong *)(param_1 + 0x58);
      lVar3 = local_res18 * 0x38;
      if ((*(byte *)(lVar3 + 0x30 + lVar10) & 1) == 0) {
        lVar9 = *(longlong *)(lVar3 + 0x20 + lVar10) - *(longlong *)(lVar3 + 0x18 + lVar10);
      }
      else {
        lVar9 = (*(longlong *)(lVar3 + 8 + lVar10) - *(longlong *)(lVar3 + lVar10) >> 1) * 2;
      }
      uVar4 = *(longlong *)(param_1 + 0x28) + 3 + lVar9;
      if (uVar5 < uVar4) {
        bVar7 = *(byte *)(lVar3 + 0x30 + lVar10) & 1;
        uVar4 = uVar5 - *(longlong *)(param_1 + 0x28);
        if (uVar4 < 0xc) {
          FUN_1800324a0(param_1 + 0x38,param_1 + 0x28);
          lVar10 = *(longlong *)(param_1 + 0x28);
          uVar5 = lVar10 + 0x2020;
          uVar4 = lVar10 + 3 + lVar9;
          local_res10 = uVar5;
          if (uVar4 < uVar5) {
            *(ulonglong *)(param_1 + 0x28) = uVar4;
          }
          else if (0xb < uVar5 - lVar10) {
            if ((bVar7 != 0) && ((uVar5 - lVar10 & 1) == 0)) {
              local_res10 = lVar10 + 0x201f;
            }
            uVar4 = local_res10;
            puVar1 = *(ulonglong **)(param_1 + 0x40);
            if ((&local_res10 < puVar1) &&
               (puVar2 = *(ulonglong **)(param_1 + 0x38), puVar2 <= &local_res10)) {
              if (puVar1 == *(ulonglong **)(param_1 + 0x48)) {
                FUN_1800354f0(param_1 + 0x38,1);
              }
              if (*(undefined8 **)(param_1 + 0x40) != (undefined8 *)0x0) {
                **(undefined8 **)(param_1 + 0x40) =
                     *(undefined8 *)
                      (*(longlong *)(param_1 + 0x38) +
                      ((longlong)&local_res10 - (longlong)puVar2 >> 3) * 8);
              }
            }
            else {
              if (puVar1 == *(ulonglong **)(param_1 + 0x48)) {
                FUN_1800354f0(param_1 + 0x38,1);
              }
              if (*(ulonglong **)(param_1 + 0x40) != (ulonglong *)0x0) {
                **(ulonglong **)(param_1 + 0x40) = uVar4;
              }
            }
            *(longlong *)(param_1 + 0x40) = *(longlong *)(param_1 + 0x40) + 8;
            lVar10 = *(longlong *)(param_1 + 0x28);
            *(ulonglong *)(param_1 + 0x28) = uVar4;
            uVar5 = uVar4 + 0x2020;
            uVar4 = (lVar10 - uVar4) + 3 + lVar9;
            if (bVar7 == 0) {
              uVar8 = uVar4 / 0x201f;
            }
            else {
              uVar8 = uVar4 / 0x201e;
            }
            for (; local_res10 = uVar5, uVar8 != 0; uVar8 = uVar8 - 1) {
              puVar1 = *(ulonglong **)(param_1 + 0x40);
              if (bVar7 == 0) {
                if ((&local_res10 < puVar1) &&
                   (puVar2 = *(ulonglong **)(param_1 + 0x38), puVar2 <= &local_res10)) {
                  if (puVar1 == *(ulonglong **)(param_1 + 0x48)) {
                    FUN_1800354f0(param_1 + 0x38,1);
                  }
                  if (*(undefined8 **)(param_1 + 0x40) != (undefined8 *)0x0) {
                    **(undefined8 **)(param_1 + 0x40) =
                         *(undefined8 *)
                          (*(longlong *)(param_1 + 0x38) +
                          ((longlong)&local_res10 - (longlong)puVar2 >> 3) * 8);
                  }
                }
                else {
                  if (puVar1 == *(ulonglong **)(param_1 + 0x48)) {
                    FUN_1800354f0(param_1 + 0x38,1);
                  }
                  if (*(ulonglong **)(param_1 + 0x40) != (ulonglong *)0x0) {
                    **(ulonglong **)(param_1 + 0x40) = uVar5;
                  }
                }
                *(longlong *)(param_1 + 0x40) = *(longlong *)(param_1 + 0x40) + 8;
                *(longlong *)(param_1 + 0x28) = *(longlong *)(param_1 + 0x28) + 0x2020;
                uVar5 = uVar5 + 0x2020;
                lVar10 = -0x201f;
              }
              else {
                uVar6 = uVar5 - 1;
                local_res10 = uVar6;
                if ((&local_res10 < puVar1) &&
                   (puVar2 = *(ulonglong **)(param_1 + 0x38), puVar2 <= &local_res10)) {
                  if (puVar1 == *(ulonglong **)(param_1 + 0x48)) {
                    FUN_1800354f0(param_1 + 0x38,1);
                  }
                  if (*(undefined8 **)(param_1 + 0x40) != (undefined8 *)0x0) {
                    **(undefined8 **)(param_1 + 0x40) =
                         *(undefined8 *)
                          (*(longlong *)(param_1 + 0x38) +
                          ((longlong)&local_res10 - (longlong)puVar2 >> 3) * 8);
                  }
                }
                else {
                  if (puVar1 == *(ulonglong **)(param_1 + 0x48)) {
                    FUN_1800354f0(param_1 + 0x38,1);
                  }
                  if (*(ulonglong **)(param_1 + 0x40) != (ulonglong *)0x0) {
                    **(ulonglong **)(param_1 + 0x40) = uVar6;
                  }
                }
                *(longlong *)(param_1 + 0x40) = *(longlong *)(param_1 + 0x40) + 8;
                *(longlong *)(param_1 + 0x28) = *(longlong *)(param_1 + 0x28) + 0x201f;
                uVar5 = uVar5 + 0x201e;
                lVar10 = -0x201e;
              }
              uVar4 = uVar4 + lVar10;
            }
            *(longlong *)(param_1 + 0x28) = *(longlong *)(param_1 + 0x28) + uVar4 + 1;
          }
        }
        else {
          if ((bVar7 != 0) && ((uVar4 & 1) == 0)) {
            uVar5 = uVar5 - 1;
            local_res10 = uVar5;
          }
          puVar1 = *(ulonglong **)(param_1 + 0x40);
          if ((&local_res10 < puVar1) &&
             (puVar2 = *(ulonglong **)(param_1 + 0x38), puVar2 <= &local_res10)) {
            if (puVar1 == *(ulonglong **)(param_1 + 0x48)) {
              FUN_1800354f0(param_1 + 0x38,1);
            }
            if (*(undefined8 **)(param_1 + 0x40) != (undefined8 *)0x0) {
              **(undefined8 **)(param_1 + 0x40) =
                   *(undefined8 *)
                    (*(longlong *)(param_1 + 0x38) +
                    ((longlong)&local_res10 - (longlong)puVar2 >> 3) * 8);
            }
          }
          else {
            if (puVar1 == *(ulonglong **)(param_1 + 0x48)) {
              FUN_1800354f0(param_1 + 0x38,1);
            }
            if (*(ulonglong **)(param_1 + 0x40) != (ulonglong *)0x0) {
              **(ulonglong **)(param_1 + 0x40) = uVar5;
            }
          }
          *(longlong *)(param_1 + 0x40) = *(longlong *)(param_1 + 0x40) + 8;
          lVar10 = *(longlong *)(param_1 + 0x28);
          *(ulonglong *)(param_1 + 0x28) = uVar5;
          lVar10 = lVar10 - uVar5;
          uVar5 = uVar5 + 0x2020;
          uVar4 = lVar10 + 3 + lVar9;
          if (bVar7 == 0) {
            uVar8 = uVar4 / 0x201f;
          }
          else {
            uVar8 = uVar4 / 0x201e;
          }
          for (; local_res10 = uVar5, uVar8 != 0; uVar8 = uVar8 - 1) {
            puVar1 = *(ulonglong **)(param_1 + 0x40);
            if (bVar7 == 0) {
              if ((&local_res10 < puVar1) &&
                 (puVar2 = *(ulonglong **)(param_1 + 0x38), puVar2 <= &local_res10)) {
                if (puVar1 == *(ulonglong **)(param_1 + 0x48)) {
                  FUN_1800354f0(param_1 + 0x38,1);
                }
                if (*(undefined8 **)(param_1 + 0x40) != (undefined8 *)0x0) {
                  **(undefined8 **)(param_1 + 0x40) =
                       *(undefined8 *)
                        (*(longlong *)(param_1 + 0x38) +
                        ((longlong)&local_res10 - (longlong)puVar2 >> 3) * 8);
                }
              }
              else {
                if (puVar1 == *(ulonglong **)(param_1 + 0x48)) {
                  FUN_1800354f0(param_1 + 0x38,1);
                }
                if (*(ulonglong **)(param_1 + 0x40) != (ulonglong *)0x0) {
                  **(ulonglong **)(param_1 + 0x40) = uVar5;
                }
              }
              *(longlong *)(param_1 + 0x40) = *(longlong *)(param_1 + 0x40) + 8;
              *(longlong *)(param_1 + 0x28) = *(longlong *)(param_1 + 0x28) + 0x2020;
              uVar5 = uVar5 + 0x2020;
              lVar10 = -0x201f;
            }
            else {
              uVar6 = uVar5 - 1;
              local_res10 = uVar6;
              if ((&local_res10 < puVar1) &&
                 (puVar2 = *(ulonglong **)(param_1 + 0x38), puVar2 <= &local_res10)) {
                if (puVar1 == *(ulonglong **)(param_1 + 0x48)) {
                  FUN_1800354f0(param_1 + 0x38,1);
                }
                if (*(undefined8 **)(param_1 + 0x40) != (undefined8 *)0x0) {
                  **(undefined8 **)(param_1 + 0x40) =
                       *(undefined8 *)
                        (*(longlong *)(param_1 + 0x38) +
                        ((longlong)&local_res10 - (longlong)puVar2 >> 3) * 8);
                }
              }
              else {
                if (puVar1 == *(ulonglong **)(param_1 + 0x48)) {
                  FUN_1800354f0(param_1 + 0x38,1);
                }
                if (*(ulonglong **)(param_1 + 0x40) != (ulonglong *)0x0) {
                  **(ulonglong **)(param_1 + 0x40) = uVar6;
                }
              }
              *(longlong *)(param_1 + 0x40) = *(longlong *)(param_1 + 0x40) + 8;
              *(longlong *)(param_1 + 0x28) = *(longlong *)(param_1 + 0x28) + 0x201f;
              uVar5 = uVar5 + 0x201e;
              lVar10 = -0x201e;
            }
            uVar4 = uVar4 + lVar10;
          }
          *(longlong *)(param_1 + 0x28) = *(longlong *)(param_1 + 0x28) + uVar4 + 1;
        }
      }
      else {
        *(ulonglong *)(param_1 + 0x28) = uVar4;
      }
      local_res18 = local_res18 + 1;
    } while (local_res18 < (ulonglong)(longlong)*(int *)(param_1 + 0x54));
    return *(undefined8 *)(param_1 + 0x28);
  }
  return *(undefined8 *)(param_1 + 0x28);
}

