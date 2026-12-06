
void FUN_1806abf40(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  ulonglong uVar1;
  ulonglong uVar2;
  longlong *plVar3;
  longlong lVar4;
  longlong lVar5;
  ulonglong uVar6;
  undefined1 auVar7 [16];
  undefined8 uVar8;
  longlong *plVar9;
  int iVar10;
  undefined8 uVar11;
  
  uVar11 = 0xfffffffffffffffe;
  iVar10 = 0;
  if (0 < *(int *)(param_1 + 8)) {
    do {
      plVar3 = *(longlong **)(param_1 + 0x18);
      lVar4 = *plVar3;
      lVar5 = **(longlong **)(param_1 + 0x10);
      uVar1 = lVar5 + lVar4;
      uVar6 = (*(longlong **)(param_1 + 0x10))[1];
      if ((uVar6 < uVar1) && (uVar2 = uVar6 + uVar1, uVar6 < uVar2)) {
        if (uVar2 == 0) {
          plVar9 = (longlong *)0x180879250;
        }
        else {
          auVar7._8_8_ = 0;
          auVar7._0_8_ = uVar2 + 0x1b >> 2;
          uVar8 = SUB168(ZEXT816(4) * auVar7,0);
          if (SUB168(ZEXT816(4) * auVar7,8) != 0) {
            uVar8 = 0xffffffffffffffff;
          }
          plVar9 = (longlong *)func_0x000180745af4(uVar8);
          *plVar9 = lVar5;
          *(undefined1 *)(lVar5 + 0x10 + (longlong)plVar9) = 0;
          plVar9[1] = uVar2;
        }
        func_0x000180746604(plVar9 + 2,*(undefined8 **)(param_1 + 0x10) + 2,
                            **(undefined8 **)(param_1 + 0x10),param_4,uVar11);
        lVar5 = *(longlong *)(param_1 + 0x10);
        *(longlong **)(param_1 + 0x10) = plVar9;
        if (lVar5 != 0x180879250) {
          ___V_YAXPEAX_Z();
        }
      }
      memmove((longlong)*(longlong **)(param_1 + 0x10) + **(longlong **)(param_1 + 0x10) + 0x10,
              plVar3 + 2,lVar4);
      **(ulonglong **)(param_1 + 0x10) = uVar1;
      *(undefined1 *)(*(longlong *)(param_1 + 0x10) + 0x10 + uVar1) = 0;
      iVar10 = iVar10 + 1;
    } while (iVar10 < *(int *)(param_1 + 8));
  }
  return;
}

