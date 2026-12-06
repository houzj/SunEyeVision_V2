
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1800eac70(longlong param_1,void *param_2)

{
  longlong *plVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  char cVar6;
  char *_Str;
  char *pcVar7;
  undefined8 uVar8;
  undefined8 uVar9;
  size_t _Size;
  longlong *plVar11;
  longlong lVar12;
  int iVar13;
  undefined1 auStack_a8 [32];
  undefined4 local_88;
  undefined8 local_80;
  longlong local_78;
  undefined8 local_68;
  undefined1 local_60 [16];
  undefined1 local_50;
  undefined7 uStack_4f;
  undefined8 local_40;
  ulonglong local_38;
  ulonglong local_30;
  size_t sVar10;
  
  local_68 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  if (param_2 != (void *)0x0) {
    _Size = 0xffffffffffffffff;
    do {
      sVar10 = _Size;
      _Size = sVar10 + 1;
    } while (*(char *)((longlong)param_2 + _Size) != '\0');
    if (_Size != 0) {
      _Str = operator_new(sVar10 + 2);
      _Str[_Size] = '\0';
      memcpy(_Str,param_2,_Size);
      pcVar7 = strtok(_Str,"; ,");
      iVar13 = 0;
      while (pcVar7 != (char *)0x0) {
        local_38 = 0xf;
        local_40 = 0;
        local_50 = 0;
        if (*pcVar7 != '\0') {
          lVar12 = -1;
          do {
            lVar12 = lVar12 + 1;
          } while (pcVar7[lVar12] != '\0');
        }
        FUN_180006300(&local_50,pcVar7);
        local_88 = CONCAT31(local_88._1_3_,DAT_1802b2207);
        FUN_180091c70(param_1 + 0xc0,local_60,0,&local_50);
        if (0xf < local_38) {
          operator_delete((void *)CONCAT71(uStack_4f,local_50));
        }
        pcVar7 = strtok((char *)0x0,"; ,");
      }
      operator_delete__(_Str);
      cVar6 = FUN_18001dbc0(2);
      if (cVar6 != '\0') {
        uVar9 = *(undefined8 *)(param_1 + 200);
        uVar8 = FUN_18001db50();
        local_88 = 0x189;
        local_80 = uVar9;
        FUN_180015b40(uVar8,2,"[%s@%d] Unsupport reenrant module list, size=%d:",
                      "CReentrantObjMgr::SetUnsupportReentrantModules");
      }
      plVar1 = (longlong *)(param_1 + 0xc0);
      puVar2 = (undefined8 *)*plVar1;
      puVar3 = (undefined8 *)*puVar2;
      while (puVar3 != puVar2) {
        plVar11 = puVar3 + 4;
        cVar6 = FUN_18001dbc0(2);
        if (cVar6 != '\0') {
          if (0xf < (ulonglong)puVar3[7]) {
            plVar11 = (longlong *)*plVar11;
          }
          uVar9 = FUN_18001db50();
          local_80 = CONCAT44(local_80._4_4_,iVar13);
          local_88 = 0x18c;
          local_78 = (longlong)plVar11;
          FUN_180015b40(uVar9,2,"[%s@%d] [%d]:%s","CReentrantObjMgr::SetUnsupportReentrantModules");
        }
        iVar13 = iVar13 + 1;
        if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
          puVar4 = (undefined8 *)puVar3[2];
          if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
            cVar6 = *(char *)((longlong)*puVar4 + 0x19);
            puVar3 = puVar4;
            puVar4 = (undefined8 *)*puVar4;
            while (cVar6 == '\0') {
              cVar6 = *(char *)((longlong)*puVar4 + 0x19);
              puVar3 = puVar4;
              puVar4 = (undefined8 *)*puVar4;
            }
          }
          else {
            cVar6 = *(char *)((longlong)puVar3[1] + 0x19);
            puVar5 = (undefined8 *)puVar3[1];
            puVar4 = puVar3;
            while ((puVar3 = puVar5, cVar6 == '\0' && (puVar4 == (undefined8 *)puVar3[2]))) {
              cVar6 = *(char *)((longlong)puVar3[1] + 0x19);
              puVar5 = (undefined8 *)puVar3[1];
              puVar4 = puVar3;
            }
          }
        }
      }
      plVar11 = (longlong *)(param_1 + 0xa8);
      if (plVar11 != plVar1) {
        FUN_180020080(plVar11,*(undefined8 *)(*plVar11 + 8));
        *(longlong *)(*plVar11 + 8) = *plVar11;
        *(longlong *)*plVar11 = *plVar11;
        *(longlong *)(*plVar11 + 0x10) = *plVar11;
        *(undefined8 *)(param_1 + 0xb0) = 0;
        FUN_1800fef00(plVar11,plVar1,0);
      }
      return 0;
    }
  }
  return 0xe0000001;
}

