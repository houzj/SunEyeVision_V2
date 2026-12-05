
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_1800a2d20(longlong param_1,longlong *param_2)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  char cVar5;
  uint uVar6;
  longlong lVar7;
  undefined8 *_Buf2;
  longlong *plVar8;
  longlong lVar9;
  ulonglong _Size;
  int iVar10;
  undefined8 *_Buf1;
  longlong local_res8;
  longlong *local_res10;
  longlong local_res18;
  
  puVar1 = *(undefined8 **)(param_1 + 0x180);
  puVar2 = (undefined8 *)*puVar1;
  iVar10 = 0;
  do {
    local_res10 = param_2;
    if (puVar2 == puVar1) {
      if ((longlong)iVar10 != param_2[1]) {
        cVar5 = FUN_18001dbc0(3);
        if (cVar5 != '\0') {
          lVar9 = param_2[1];
          if ((DAT_1802b2218 & 1) == 0) {
            DAT_1802b2218 = DAT_1802b2218 | 1;
            _DAT_1802b2230 = 1;
            DAT_1802b2238 = 0;
            DAT_1802b2240 = 0;
            uRam00000001802b2248 = 0;
            DAT_1802b2250 = 0;
            uRam00000001802b2258 = 0;
            DAT_1802b2260 = 0;
            uRam00000001802b2268 = 0;
            _DAT_1802b2270 = 0;
            atexit(thunk_FUN_18001da80);
          }
          FUN_180015b40(&DAT_1802b2230,3,"[%s@%d] set %d io, success %d io",
                        "CGroupNode::SetGroupIOReportMode",0x165,lVar9,iVar10);
        }
        return 0xe000001f;
      }
      return 0;
    }
    _Buf1 = puVar2 + 3;
    lVar7 = FUN_1800202d0(param_2,_Buf1);
    lVar9 = *param_2;
    if (lVar7 == lVar9) {
LAB_1800a2ddd:
      local_res18 = lVar9;
      plVar8 = &local_res18;
    }
    else {
      uVar3 = *(ulonglong *)(lVar7 + 0x30);
      _Buf2 = (undefined8 *)(lVar7 + 0x20);
      if (0xf < *(ulonglong *)(lVar7 + 0x38)) {
        _Buf2 = (undefined8 *)*_Buf2;
      }
      uVar4 = puVar2[5];
      if (0xf < (ulonglong)puVar2[6]) {
        _Buf1 = (undefined8 *)*_Buf1;
      }
      _Size = uVar3;
      if (uVar4 < uVar3) {
        _Size = uVar4;
      }
      if (_Size == 0) {
        uVar6 = 0;
      }
      else {
        uVar6 = memcmp(_Buf1,_Buf2,_Size);
      }
      if (uVar6 == 0) {
        if (uVar4 < uVar3) goto LAB_1800a2ddd;
        uVar6 = (uint)(uVar4 != uVar3);
      }
      if ((int)uVar6 < 0) goto LAB_1800a2ddd;
      local_res8 = lVar7;
      plVar8 = &local_res8;
    }
    lVar7 = *plVar8;
    if (lVar7 != lVar9) {
      *(undefined4 *)((longlong)puVar2 + 0x14) = *(undefined4 *)(lVar7 + 0x40);
      cVar5 = FUN_18001dbc0(1);
      if (cVar5 != '\0') {
        if (*(ulonglong *)(lVar7 + 0x38) < 0x10) {
          lVar9 = lVar7 + 0x20;
        }
        else {
          lVar9 = *(longlong *)(lVar7 + 0x20);
        }
        if ((DAT_1802b2218 & 1) == 0) {
          DAT_1802b2218 = DAT_1802b2218 | 1;
          DAT_1802b2238 = 0;
          _DAT_1802b2270 = 0;
          _DAT_1802b2230 = 1;
          DAT_1802b2240 = 0;
          uRam00000001802b2248 = 0;
          DAT_1802b2250 = 0;
          uRam00000001802b2258 = 0;
          DAT_1802b2260 = 0;
          uRam00000001802b2268 = 0;
          atexit(thunk_FUN_18001da80);
        }
        FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] set %s mode %d","CGroupNode::SetGroupIOReportMode",
                      0x15e,lVar9,*(undefined4 *)(lVar7 + 0x40));
      }
      iVar10 = iVar10 + 1;
    }
    puVar2 = (undefined8 *)*puVar2;
    param_2 = local_res10;
  } while( true );
}

