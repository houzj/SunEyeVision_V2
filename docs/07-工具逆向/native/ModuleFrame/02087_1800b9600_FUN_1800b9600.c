
undefined8 FUN_1800b9600(longlong param_1,longlong param_2,void *param_3,int param_4)

{
  char cVar1;
  bool bVar2;
  char cVar3;
  undefined8 uVar4;
  char *pcVar5;
  void *_Dst;
  longlong lVar6;
  rsize_t _DstSize;
  longlong lVar7;
  int iVar8;
  
  lVar6 = *(longlong *)(param_1 + 0x148);
  _DstSize = (rsize_t)param_4;
  if (lVar6 == 0) {
    cVar3 = FUN_18001dbc0(4);
    if (cVar3 != '\0') {
      uVar4 = FUN_18001db50();
      FUN_180015b40(uVar4,4,
                    "[%s@%d] Module[%d] ModuleDataCache isn\'t null, SetBinaryDataToCache fail",
                    "CModuleNode::SetBinaryDataToCache",0x112,*(undefined4 *)(param_1 + 0x2c));
    }
    uVar4 = 0xe0000302;
  }
  else {
    iVar8 = 0;
    bVar2 = false;
    if (0 < *(int *)(lVar6 + 0x58490)) {
      do {
        pcVar5 = (char *)(lVar6 + 0x58498 + (longlong)iVar8 * 0x118);
        lVar7 = param_2 - (longlong)pcVar5;
        do {
          cVar3 = *pcVar5;
          cVar1 = pcVar5[lVar7];
          if (cVar3 != cVar1) break;
          pcVar5 = pcVar5 + 1;
        } while (cVar1 != '\0');
        if (cVar3 == cVar1) {
          bVar2 = true;
          break;
        }
        iVar8 = iVar8 + 1;
        bVar2 = false;
      } while (iVar8 < *(int *)(lVar6 + 0x58490));
      if (0x7f < iVar8) {
        cVar3 = FUN_18001dbc0(4);
        if (cVar3 != '\0') {
          uVar4 = FUN_18001db50();
          FUN_180015b40(uVar4,4,
                        "[%s@%d] Module[%d] ModuleDataCache is full, can\'t set binary data.",
                        "CModuleNode::SetBinaryDataToCache",0x124,*(undefined4 *)(param_1 + 0x2c));
        }
        return 0xe000001a;
      }
    }
    lVar6 = (longlong)iVar8 * 0x118 + lVar6;
    if ((bVar2) && (*(void **)(lVar6 + 0x585a0) != (void *)0x0)) {
      operator_delete__(*(void **)(lVar6 + 0x585a0));
      *(undefined8 *)(lVar6 + 0x585a0) = 0;
      *(undefined4 *)(lVar6 + 0x585a8) = 0;
    }
    _Dst = (void *)thunk_FUN_1801e90b0(_DstSize,&DAT_1802b1a11);
    *(void **)(lVar6 + 0x585a0) = _Dst;
    if (_Dst == (void *)0x0) {
      cVar3 = FUN_18001dbc0(4);
      if (cVar3 != '\0') {
        uVar4 = FUN_18001db50();
        FUN_180015b40(uVar4,4,"[%s@%d] Module[%d] allocate memory fail",
                      "CModuleNode::SetBinaryDataToCache",0x133,*(undefined4 *)(param_1 + 0x2c));
      }
      uVar4 = 0xe0000002;
    }
    else {
      *(int *)(lVar6 + 0x585a8) = param_4;
      memcpy_s(_Dst,_DstSize,param_3,_DstSize);
      uVar4 = 0;
    }
  }
  return uVar4;
}

