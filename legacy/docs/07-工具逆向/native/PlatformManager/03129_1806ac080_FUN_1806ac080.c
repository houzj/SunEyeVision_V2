
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806ac080(undefined8 *param_1,longlong *param_2)

{
  ulonglong uVar1;
  ulonglong uVar2;
  byte bVar3;
  longlong lVar4;
  undefined1 auVar5 [16];
  undefined1 auVar6 [16];
  undefined8 uVar7;
  longlong *plVar8;
  undefined8 uVar9;
  longlong lVar10;
  int *piVar11;
  ulonglong uVar12;
  int iVar13;
  undefined4 uVar14;
  longlong lVar15;
  ulonglong uVar16;
  undefined1 auStack_98 [32];
  undefined8 *puStack_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  char acStack_60 [32];
  ulonglong uStack_40;
  
  uStack_68 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  iVar13 = 0;
  piVar11 = (int *)*param_1;
  puStack_78 = param_1;
  if (0 < *piVar11) {
    do {
      uVar9 = uRam0000000180856eb0;
      uVar7 = uRam0000000180856ea0;
      lVar15 = (longlong)iVar13;
      bVar3 = *(byte *)(lVar15 + 0x10 + (longlong)piVar11);
      if (bVar3 == 0x26) {
        if ((((int)*(undefined8 *)piVar11 + -2 <= iVar13) ||
            (*(char *)((longlong)(iVar13 + 1) + 0x10 + (longlong)piVar11) != '#')) ||
           (*(char *)((longlong)(iVar13 + 2) + 0x10 + (longlong)piVar11) != 'x')) {
          uVar16 = (ulonglong)uRam0000000180856ea8;
          lVar15 = *(longlong *)*param_2;
          uVar1 = lVar15 + uVar16;
          uVar12 = ((longlong *)*param_2)[1];
          if ((uVar12 < uVar1) && (uVar2 = uVar12 + uVar1, uVar12 < uVar2)) {
            uStack_70 = 0x180879250;
            if (uVar2 == 0) {
              plVar8 = (longlong *)0x180879250;
            }
            else {
              auVar6._8_8_ = 0;
              auVar6._0_8_ = uVar2 + 0x1b >> 2;
              uVar9 = SUB168(ZEXT816(4) * auVar6,0);
              if (SUB168(ZEXT816(4) * auVar6,8) != 0) {
                uVar9 = 0xffffffffffffffff;
              }
              plVar8 = (longlong *)func_0x000180745af4(uVar9);
              *plVar8 = lVar15;
              *(undefined1 *)(lVar15 + 0x10 + (longlong)plVar8) = 0;
              plVar8[1] = uVar2;
            }
            func_0x000180746604(plVar8 + 2,(undefined8 *)*param_2 + 2,*(undefined8 *)*param_2);
            lVar15 = *param_2;
            *param_2 = (longlong)plVar8;
            if (lVar15 != 0x180879250) {
              ___V_YAXPEAX_Z();
            }
          }
          memmove(*param_2 + *(longlong *)*param_2 + 0x10,uVar7,uVar16);
          *(ulonglong *)*param_2 = uVar1;
          *(undefined1 *)(*param_2 + 0x10 + uVar1) = 0;
          goto code_r0x0001806ac400;
        }
        if (iVar13 < (int)*(undefined8 *)piVar11 + -1) {
          do {
            lVar4 = *(longlong *)*param_2;
            uVar1 = lVar4 + 1;
            uVar12 = ((longlong *)*param_2)[1];
            if ((uVar12 < uVar1) && (uVar16 = uVar12 + uVar1, uVar12 < uVar16)) {
              uStack_70 = 0x180879250;
              if (uVar16 == 0) {
                plVar8 = (longlong *)0x180879250;
              }
              else {
                auVar5._8_8_ = 0;
                auVar5._0_8_ = uVar16 + 0x1b >> 2;
                uVar7 = SUB168(ZEXT816(4) * auVar5,0);
                if (SUB168(ZEXT816(4) * auVar5,8) != 0) {
                  uVar7 = 0xffffffffffffffff;
                }
                plVar8 = (longlong *)func_0x000180745af4(uVar7);
                *plVar8 = lVar4;
                *(undefined1 *)(lVar4 + 0x10 + (longlong)plVar8) = 0;
                plVar8[1] = uVar16;
              }
              func_0x000180746604(plVar8 + 2,(undefined8 *)*param_2 + 2,*(undefined8 *)*param_2);
              lVar4 = *param_2;
              *param_2 = (longlong)plVar8;
              if (lVar4 != 0x180879250) {
                ___V_YAXPEAX_Z();
              }
            }
            memmove(*param_2 + *(longlong *)*param_2 + 0x10,
                    (longlong)piVar11 + (longlong)iVar13 + 0x10,1);
            *(ulonglong *)*param_2 = uVar1;
            *(undefined1 *)(*param_2 + 0x10 + uVar1) = 0;
            iVar13 = iVar13 + 1;
            piVar11 = (int *)*puStack_78;
          } while ((*(char *)((longlong)piVar11 + lVar15 + 0x11) != ';') &&
                  (lVar15 = lVar15 + 1, iVar13 < *piVar11 + -1));
        }
      }
      else {
        if (bVar3 == 0x3c) {
          uVar16 = (ulonglong)uRam0000000180856eb8;
          uVar12 = *(longlong *)*param_2 + uVar16;
          uVar1 = ((longlong *)*param_2)[1];
          if (uVar1 < uVar12) {
            FUN_1806ab9e0(param_2,uVar1 + uVar12);
          }
          memmove(*param_2 + *(longlong *)*param_2 + 0x10,uVar9,uVar16);
          *(ulonglong *)*param_2 = uVar12;
          *(undefined1 *)(*param_2 + 0x10 + uVar12) = 0;
        }
        else {
          uVar7 = uRam0000000180856ec0;
          uVar14 = uRam0000000180856ec8;
          if (((bVar3 == 0x3e) ||
              (uVar7 = uRam0000000180856ed0, uVar14 = uRam0000000180856ed8, bVar3 == 0x22)) ||
             (uVar7 = uRam0000000180856ee0, uVar14 = uRam0000000180856ee8, bVar3 == 0x27)) {
            FUN_1806abb70(param_2,uVar7,uVar14);
          }
          else if (bVar3 < 0x20) {
            FUN_1806ae650(acStack_60,0x20,&UNK_1807ec9d8,bVar3);
            lVar15 = -1;
            do {
              lVar10 = lVar15 + 1;
              lVar4 = lVar15 + 1;
              lVar15 = lVar10;
            } while (acStack_60[lVar4] != '\0');
            lVar15 = (longlong)(int)lVar10;
            uVar12 = *(longlong *)*param_2 + lVar15;
            uVar1 = ((longlong *)*param_2)[1];
            if (uVar1 < uVar12) {
              FUN_1806ab9e0(param_2,uVar1 + uVar12);
            }
            memmove(*param_2 + *(longlong *)*param_2 + 0x10,acStack_60,lVar15);
            *(ulonglong *)*param_2 = uVar12;
            *(undefined1 *)(*param_2 + 0x10 + uVar12) = 0;
          }
          else {
            FUN_1806abbf0(param_2,bVar3);
          }
        }
code_r0x0001806ac400:
        iVar13 = iVar13 + 1;
      }
      piVar11 = (int *)*puStack_78;
    } while (iVar13 < *piVar11);
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_98);
  return;
}

