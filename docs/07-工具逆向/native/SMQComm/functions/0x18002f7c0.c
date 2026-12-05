// rea decompile_all
// name: FUN_18002f7c0
// address: 0x18002f7c0
// body: available
// range: 0x18002f7c0-0x18002fb1c inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18002fa96 with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_18002f7c0(longlong param_1,longlong param_2,longlong param_3)

{
  LPCRITICAL_SECTION lpCriticalSection;
  uint uVar1;
  void *_Src;
  longlong lVar2;
  code *pcVar3;
  undefined4 uVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  void *_Dst;
  longlong lVar8;
  int iVar9;
  int iVar10;
  int iVar11;
  undefined4 uVar12;
  undefined8 in_stack_ffffffffffffff60;
  undefined4 uVar13;
  undefined4 local_88 [2];
  undefined8 local_80;
  undefined8 local_78;
  void *local_70;
  uint local_68;
  undefined4 local_64;
  undefined2 local_60;
  char local_5e;
  undefined4 local_5d;
  undefined1 local_59;
  longlong local_58;
  longlong local_50;
  longlong local_48;
  undefined8 local_40;
  
  local_58 = param_2;
  if (param_3 == 0) {
    cVar5 = FUN_180002bf0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_180002910();
      FUN_180002af0(uVar7,4,"[%s@%d] pIocp is null","CMQCommBase::PushSliceModeBufToList",0x291);
    }
    return 0xffffffff;
  }
  _Src = *(void **)(param_3 + 0x18);
  uVar1 = *(uint *)(param_3 + 0x24);
  if ((_Src == (void *)0x0) || (uVar1 == 0)) {
    cVar5 = FUN_180002bf0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_180002910();
      FUN_180002af0(uVar7,4,"[%s@%d] pRecvData[%p],dwDataLen[%d]",
                    "CMQCommBase::PushSliceModeBufToList",0x298,_Src,uVar1);
    }
    uVar7 = 0xffffffff;
  }
  else {
    local_40 = *(undefined8 *)(param_3 + 0x40);
    iVar10 = *(int *)(param_3 + 0x2c);
    iVar11 = uVar1 / uVar1 + uVar1 % uVar1;
    iVar9 = 0;
    if ((iVar10 + uVar1 < *(uint *)(param_2 + 0xc)) && (iVar9 = 0, iVar10 != 0x18)) {
      iVar9 = 1;
    }
    iVar6 = 0;
    if ((iVar10 != 0) && (iVar6 = 0, iVar10 + uVar1 == *(uint *)(param_2 + 0xc))) {
      iVar6 = 1;
    }
    iVar10 = 0;
    if (0 < iVar11) {
      local_48 = (longlong)iVar9;
      local_50 = (longlong)iVar6;
      uVar12 = 0;
      do {
        uVar7 = FUN_180005ca0();
        local_88[0] = 0;
        _Dst = (void *)FUN_18002cc70(uVar7,uVar12,local_88);
        cVar5 = FUN_180002bf0(0);
        uVar4 = local_88[0];
        uVar13 = (undefined4)((ulonglong)in_stack_ffffffffffffff60 >> 0x20);
        if (cVar5 != '\0') {
          uVar7 = FUN_180002910();
          in_stack_ffffffffffffff60 = CONCAT44(uVar13,uVar12);
          FUN_180002af0(uVar7,0,
                        "[%s@%d] CCCpop buffer from Pool,want buffer size[%d]---real buffersize[%d]"
                        ,"CMemPool::PopMemFromPoolRetSize",0xad,in_stack_ffffffffffffff60,uVar4);
        }
        if (_Dst == (void *)0x0) {
          cVar5 = FUN_180002bf0(4);
          if (cVar5 != '\0') {
            uVar7 = FUN_180002910();
            FUN_180002af0(uVar7,4,"[%s@%d] pop mem from pool failed",
                          "CMQCommBase::PushSliceModeBufToList",0x2b3);
          }
          return 0xffffffff;
        }
        memcpy(_Dst,_Src,(ulonglong)uVar1);
        local_5d = 0;
        local_59 = 0;
        local_80 = local_40;
        local_78 = 0;
        local_60 = *(undefined2 *)(local_58 + 0x12);
        local_64 = uVar4;
        if (local_48 == 0) {
          if (local_50 == 0) {
            if (iVar11 == 1) {
              local_5e = '\0';
            }
            else {
              local_5e = (iVar10 != 0) + '\x01';
            }
          }
          else {
            local_5e = '\x03';
          }
        }
        else {
          local_5e = '\x02';
        }
        lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 0x30);
        local_70 = _Dst;
        local_68 = uVar1;
        if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
          EnterCriticalSection(lpCriticalSection);
        }
        lVar2 = *(longlong *)(param_1 + 0x58);
        lVar8 = FUN_180030510();
        if (*(longlong *)(param_1 + 0x60) == 0x492492492492491) {
          std::_Xlength_error("list<T> too long");
          pcVar3 = (code *)swi(3);
          uVar7 = (*pcVar3)();
          return uVar7;
        }
        *(longlong *)(param_1 + 0x60) = *(longlong *)(param_1 + 0x60) + 1;
        *(longlong *)(lVar2 + 8) = lVar8;
        **(longlong **)(lVar8 + 8) = lVar8;
        if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
          LeaveCriticalSection(lpCriticalSection);
        }
        if ((undefined8 *)(param_1 + 0x28) != (undefined8 *)0x0) {
          ReleaseSemaphore(*(HANDLE *)(param_1 + 0x28),1,(LPLONG)0x0);
        }
        iVar10 = iVar10 + 1;
        uVar12 = uVar4;
      } while (iVar10 < iVar11);
    }
    uVar7 = 0;
  }
  return uVar7;
}

