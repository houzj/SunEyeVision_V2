// rea decompile_all
// name: FUN_18002d0b0
// address: 0x18002d0b0
// body: available
// range: 0x18002d0b0-0x18002d244 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18002d1bd with no resolved callee; its no-return basis is unknown.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18002d0b0(longlong param_1,void *param_2,int param_3)

{
  LPCRITICAL_SECTION lpCriticalSection;
  longlong lVar1;
  code *pcVar2;
  void *pvVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  longlong lVar7;
  longlong *plVar8;
  undefined1 auStack_78 [32];
  undefined4 local_58;
  void *local_50;
  longlong local_48;
  longlong local_40;
  void *local_38;
  ulonglong local_30;
  
  if (param_2 != (void *)0x0) {
    local_30 = DAT_18005c000 ^ (ulonglong)auStack_78;
    if (0 < param_3) {
      local_38 = param_2;
      if (*(char *)((longlong)param_3 + 1 + (longlong)param_2) == '$') {
        cVar4 = FUN_180002bf0(3);
        if (cVar4 != '\0') {
          uVar6 = FUN_180002910();
          local_58 = 0xba;
          local_50 = param_2;
          FUN_180002af0(uVar6,3,"[%s@%d] -------------------------del,pBuff[%p]",
                        "CMemPool::PushMemToPool");
        }
        operator_delete__(param_2);
        local_38 = (void *)0x0;
      }
      pvVar3 = local_38;
      iVar5 = FUN_18002d250(param_1,param_3,0xffffffff);
      if (iVar5 < 0) {
        operator_delete__(pvVar3);
      }
      else {
        lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 0x10);
        if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
          EnterCriticalSection(lpCriticalSection);
        }
        plVar8 = (longlong *)((longlong)iVar5 * 0x10 + *(longlong *)(param_1 + 0x38));
        lVar1 = *plVar8;
        lVar7 = FUN_18002d9b0();
        if (plVar8[1] == 0xaaaaaaaaaaaaaa9) {
          std::_Xlength_error("list<T> too long");
          pcVar2 = (code *)swi(3);
          (*pcVar2)();
          return;
        }
        plVar8[1] = plVar8[1] + 1;
        *(longlong *)(lVar1 + 8) = lVar7;
        **(longlong **)(lVar7 + 8) = lVar7;
        cVar4 = FUN_180002bf0(1);
        if (cVar4 != '\0') {
          lVar1 = plVar8[1];
          uVar6 = FUN_180002910();
          local_50 = (void *)CONCAT44(local_50._4_4_,iVar5);
          local_58 = 0xce;
          local_48 = lVar1;
          local_40 = param_1;
          FUN_180002af0(uVar6,1,"[%s@%d] Push buff to Pool,iIndex[%d]---lst num[%d],this[%p]",
                        "CMemPool::PushMemToPool");
        }
        if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
          LeaveCriticalSection(lpCriticalSection);
        }
      }
    }
  }
  return;
}

