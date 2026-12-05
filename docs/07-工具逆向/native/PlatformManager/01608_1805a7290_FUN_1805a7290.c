
int FUN_1805a7290(longlong param_1,undefined4 param_2,undefined4 param_3,undefined4 param_4,
                 undefined1 param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined8 *puVar4;
  char cVar5;
  int iVar6;
  undefined4 uVar7;
  longlong lVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined8 uVar11;
  undefined *puVar12;
  undefined4 uVar13;
  undefined8 in_stack_ffffffffffffff70;
  undefined8 *puStack_80;
  longlong *plStack_78;
  undefined8 uStack_70;
  longlong *plStack_68;
  undefined8 uStack_60;
  longlong *plStack_58;
  undefined8 uStack_50;
  longlong *plStack_48;
  undefined8 *puStack_40;
  undefined8 *puStack_38;
  undefined8 uStack_30;
  
  FUN_1805a9660();
  puStack_80 = (undefined8 *)FUN_180746068(0x2b8,0x180878bb9);
  lVar8 = 0;
  if (puStack_80 != (undefined8 *)0x0) {
    lVar8 = FUN_1805b4ab0(puStack_80);
  }
  if (lVar8 == 0) {
    if ((uRam00000001808793b0 & 1) == 0) {
      uRam00000001808793b0 = uRam00000001808793b0 | 1;
      uRam0000000180879360 = 1;
      lRam0000000180879368 = 0;
      plRam0000000180879370 = (longlong *)0x0;
      uRam0000000180879378 = 0;
      uRam0000000180879380 = 0;
      uRam0000000180879388 = 0;
      uRam0000000180879390 = 0;
      uRam0000000180879398 = 0;
      uRam00000001808793a0 = 0;
      FUN_180745c88(&UNK_18075e4e0);
    }
    plVar3 = plRam0000000180879370;
    lVar8 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar8 == 0) {
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar3 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar3 + 8))(plVar3);
          }
        }
      }
    }
    else {
      iVar6 = *(int *)(lVar8 + 0x40);
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar3 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar3 + 8))(plVar3);
          }
        }
      }
      if (iVar6 < 5) {
        if ((uRam00000001808793b0 & 1) == 0) {
          uRam00000001808793b0 = uRam00000001808793b0 | 1;
          uRam0000000180879360 = 1;
          lRam0000000180879368 = 0;
          plRam0000000180879370 = (longlong *)0x0;
          uRam0000000180879378 = 0;
          uRam0000000180879380 = 0;
          uRam0000000180879388 = 0;
          uRam0000000180879390 = 0;
          uRam0000000180879398 = 0;
          uRam00000001808793a0 = 0;
          FUN_180745c88(&UNK_18075e4e0);
        }
        uVar13 = 0x47;
        puVar12 = &UNK_1807cdcd8;
code_r0x0001805a7ab4:
        uVar11 = 0x180879360;
        goto code_r0x0001805a7abb;
      }
    }
  }
  else {
    uStack_70 = 0;
    plStack_68 = (longlong *)0x0;
    FUN_1805a9db0(&uStack_70,lVar8);
    plVar3 = *(longlong **)(param_1 + 0x28);
    *(longlong **)(param_1 + 0x28) = plStack_68;
    *(undefined8 *)(param_1 + 0x20) = uStack_70;
    plStack_68 = plVar3;
    if (plVar3 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar3 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar3)(plVar3);
        LOCK();
        piVar2 = (int *)((longlong)plVar3 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_68 + 8))();
        }
      }
    }
    puVar9 = (undefined8 *)FUN_180746068(0x160,0x180878bb9);
    if (puVar9 == (undefined8 *)0x0) {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        if ((uRam00000001808793b0 & 1) == 0) {
          uRam00000001808793b0 = uRam00000001808793b0 | 1;
          uRam0000000180879360 = 1;
          lRam0000000180879368 = 0;
          plRam0000000180879370 = (longlong *)0x0;
          uRam0000000180879378 = 0;
          uRam0000000180879380 = 0;
          uRam0000000180879388 = 0;
          uRam0000000180879390 = 0;
          uRam0000000180879398 = 0;
          uRam00000001808793a0 = 0;
          FUN_180745c88(&UNK_18075e4e0);
        }
        uVar13 = 0x51;
        puVar12 = &UNK_1807cdd58;
        goto code_r0x0001805a7ab4;
      }
    }
    else {
      func_0x000180593e30();
      *(undefined4 *)(puVar9 + 0x2a) = 0xffffffff;
      *(undefined8 *)((longlong)puVar9 + 0x154) = 0;
      *(undefined4 *)((longlong)puVar9 + 0x15c) = 0xffffffff;
      *puVar9 = &UNK_1807cd620;
      uStack_60 = 0;
      plStack_58 = (longlong *)0x0;
      FUN_1805a9e20(&uStack_60,puVar9);
      plVar3 = *(longlong **)(param_1 + 0x38);
      *(longlong **)(param_1 + 0x38) = plStack_58;
      *(undefined8 *)(param_1 + 0x30) = uStack_60;
      plStack_58 = plVar3;
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar3 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_58 + 8))();
          }
        }
      }
      puVar9 = (undefined8 *)0x0;
      puVar10 = (undefined8 *)FUN_180746068(0x1d8,0x180878bb9);
      puStack_80 = puVar10;
      if (puVar10 != (undefined8 *)0x0) {
        puVar9 = puVar10;
        func_0x000180593e30();
        *(undefined4 *)(puVar9 + 0x2a) = 0xffffffff;
        *(undefined8 *)((longlong)puVar9 + 0x154) = 0;
        *(undefined4 *)((longlong)puVar9 + 0x15c) = 0xffffffff;
        *puVar9 = &UNK_1807cdae8;
        FUN_180697600(puVar9 + 0x2c);
        puVar10[0x2c] = &UNK_1807ea060;
        puVar9 = puVar10;
      }
      if (puVar9 == (undefined8 *)0x0) {
        cVar5 = FUN_18057a5b0(4);
        if (cVar5 != '\0') {
          uVar11 = FUN_18057a310();
          uVar13 = 0x5b;
          puVar12 = &UNK_1807cdd90;
code_r0x0001805a7abb:
          FUN_18057a4b0(uVar11,4,puVar12,&UNK_1807cdcc0,uVar13);
        }
      }
      else {
        puStack_80 = (undefined8 *)0x0;
        plStack_78 = (longlong *)0x0;
        FUN_1805a9e90(&puStack_80,puVar9);
        plVar3 = *(longlong **)(param_1 + 0x48);
        *(longlong **)(param_1 + 0x48) = plStack_78;
        *(undefined8 **)(param_1 + 0x40) = puStack_80;
        plStack_78 = plVar3;
        if (plVar3 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar3 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar3)(plVar3);
            LOCK();
            piVar2 = (int *)((longlong)plVar3 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plStack_78 + 8))();
            }
          }
        }
        puVar9 = (undefined8 *)FUN_180746068(0x158,0x180878bb9);
        if (puVar9 != (undefined8 *)0x0) {
          func_0x000180593e30();
          *puVar9 = &UNK_1807cf5c0;
          *(undefined4 *)(puVar9 + 0x2a) = 0;
          *(undefined4 *)((longlong)puVar9 + 0x154) = 1;
          uStack_50 = 0;
          plStack_48 = (longlong *)0x0;
          FUN_1805a9f00(&uStack_50,puVar9);
          plVar3 = *(longlong **)(param_1 + 0x58);
          *(longlong **)(param_1 + 0x58) = plStack_48;
          *(undefined8 *)(param_1 + 0x50) = uStack_50;
          plStack_48 = plVar3;
          if (plVar3 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar3 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar3)(plVar3);
              LOCK();
              piVar2 = (int *)((longlong)plVar3 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plStack_48 + 8))();
              }
            }
          }
          lVar8 = *(longlong *)(param_1 + 0x20);
          *(undefined4 *)(lVar8 + 0x1c0) = param_2;
          *(undefined1 *)(lVar8 + 0x1c4) = param_5;
          puStack_40 = (undefined8 *)0x0;
          puStack_38 = (undefined8 *)0x0;
          uStack_30 = 0;
          FUN_1805a7df0(param_1,&puStack_40);
          puVar4 = puStack_38;
          puVar10 = puStack_40;
          uVar13 = (undefined4)((ulonglong)in_stack_ffffffffffffff70 >> 0x20);
          for (puVar9 = puStack_40; puVar9 != puVar4; puVar9 = puVar9 + 1) {
            iVar6 = (**(code **)(*(longlong *)*puVar9 + 0x10))((longlong *)*puVar9,param_3,param_4);
            uVar13 = (undefined4)((ulonglong)in_stack_ffffffffffffff70 >> 0x20);
            if (iVar6 != 0) {
              cVar5 = FUN_18057a5b0(4);
              if (cVar5 != '\0') {
                uVar11 = FUN_18057a310();
                FUN_18057a4b0(uVar11,4,&UNK_1807cde50,&UNK_1807cdcc0,0x7b);
              }
              cVar5 = FUN_18057a5b0(4);
              if (cVar5 != '\0') {
                uVar11 = FUN_18057a310();
                FUN_18057a4b0(uVar11,4,&UNK_1807cde50,&UNK_1807cdcc0,0x82);
              }
              goto code_r0x0001805a7782;
            }
          }
          lVar8 = CreateEventW(0,0,0,0);
          *(longlong *)(param_1 + 0x60) = lVar8;
          if (lVar8 == 0) {
            iVar6 = -0x1ffffffe;
            cVar5 = FUN_18057a5b0(4);
            if (cVar5 != '\0') {
              uVar7 = GetLastError();
              uVar11 = FUN_18057a310();
              FUN_18057a4b0(uVar11,4,&UNK_1807cde70,&UNK_1807cdcc0,0x8a,CONCAT44(uVar13,uVar7));
            }
          }
          else {
            lVar8 = CreateEventW(0,0,0,0);
            *(longlong *)(param_1 + 0x68) = lVar8;
            if (lVar8 == 0) {
              iVar6 = -0x1ffffffe;
              cVar5 = FUN_18057a5b0(4);
              if (cVar5 != '\0') {
                uVar7 = GetLastError();
                uVar11 = FUN_18057a310();
                FUN_18057a4b0(uVar11,4,&UNK_1807cddd0,&UNK_1807cdcc0,0x92,CONCAT44(uVar13,uVar7));
              }
            }
            else {
              lVar8 = CreateEventW(0,0,0,0);
              *(longlong *)(param_1 + 0x70) = lVar8;
              if (lVar8 == 0) {
                iVar6 = -0x1ffffffe;
                cVar5 = FUN_18057a5b0(4);
                if (cVar5 != '\0') {
                  uVar7 = GetLastError();
                  uVar11 = FUN_18057a310();
                  FUN_18057a4b0(uVar11,4,&UNK_1807cde10,&UNK_1807cdcc0,0x9a,CONCAT44(uVar13,uVar7));
                }
              }
              else {
                *(undefined1 *)(param_1 + 8) = 0;
                lVar8 = CreateEventW(0,0,0,0);
                *(longlong *)(param_1 + 0x18) = lVar8;
                if (lVar8 == 0) {
                  iVar6 = -0x1ffffffe;
                  cVar5 = FUN_18057a5b0(4);
                  if (cVar5 != '\0') {
                    uVar7 = GetLastError();
                    uVar11 = FUN_18057a310();
                    FUN_18057a4b0(uVar11,4,&UNK_1807cdf10,&UNK_1807cdcc0,0xa3,CONCAT44(uVar13,uVar7)
                                 );
                  }
                }
                else {
                  uVar13 = 0;
                  lVar8 = _beginthreadex(0,0,FUN_1805a6e60,param_1,0,0);
                  *(longlong *)(param_1 + 0x10) = lVar8;
                  if (lVar8 != 0) {
                    if (((lVar8 == 0) || (iVar6 = SetThreadPriority(lVar8,0xf), iVar6 == 0)) &&
                       (cVar5 = FUN_18057a5b0(4), cVar5 != '\0')) {
                      uVar7 = GetLastError();
                      uVar11 = FUN_18057a310();
                      FUN_18057a4b0(uVar11,4,&UNK_1807cdeb0,&UNK_1807cdcc0,0xb0,
                                    CONCAT44(uVar13,uVar7));
                    }
                    if (puVar10 == (undefined8 *)0x0) {
                      return 0;
                    }
                    __3_YAXPEAX_Z(puVar10);
                    return 0;
                  }
                  iVar6 = -0x1fffffea;
                  cVar5 = FUN_18057a5b0(4);
                  if (cVar5 != '\0') {
                    uVar7 = GetLastError();
                    uVar11 = FUN_18057a310();
                    FUN_18057a4b0(uVar11,4,&UNK_1807cdf60,&UNK_1807cdcc0,0xaa,CONCAT44(uVar13,uVar7)
                                 );
                  }
                }
              }
            }
          }
code_r0x0001805a7782:
          if (puVar10 != (undefined8 *)0x0) {
            __3_YAXPEAX_Z(puVar10);
          }
          goto code_r0x0001805a7ad1;
        }
        cVar5 = FUN_18057a5b0(4);
        if (cVar5 != '\0') {
          uVar11 = FUN_18057a310();
          uVar13 = 0x65;
          puVar12 = &UNK_1807cdd18;
          goto code_r0x0001805a7abb;
        }
      }
    }
  }
  iVar6 = -0x1ffffffd;
code_r0x0001805a7ad1:
  FUN_1805a7b00(param_1);
  return iVar6;
}

