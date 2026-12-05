// rea decompile_all
// name: CHKR_CommunicationHkrmq::__autoclassinit2
// address: 0x1800017c0
// body: available
// range: 0x1800017c0-0x1800017c9 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x1800017c5 to 0x18000d624 MSVCR120.DLL::memset (external=false, thunk=true, hasNoReturn=false); fallthrough is excluded by Ghidra's flow model. The reason for the terminal flow is not established by this observation.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB scommunication.pdb (GUID 841ccbd4-0ebd-4a53-a04c-611dd105972e, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* public: void __cdecl CHKR_CommunicationHkrmq::__autoclassinit2(unsigned __int64) __ptr64 */

void __thiscall
CHKR_CommunicationHkrmq::__autoclassinit2(CHKR_CommunicationHkrmq *this,__uint64 param_1)

{
                    /* 0x17c0  295  ?__autoclassinit2@CHKR_CommunicationHkrmq@@QEAAX_K@Z
                       0x17c0  296  ?__autoclassinit2@CHKR_CommunicationHkrmqPairC@@QEAAX_K@Z
                       0x17c0  297  ?__autoclassinit2@CHKR_CommunicationHkrmqPairS@@QEAAX_K@Z
                       0x17c0  298  ?__autoclassinit2@CHKR_CommunicationHkrmqPub@@QEAAX_K@Z
                       0x17c0  299  ?__autoclassinit2@CHKR_CommunicationHkrmqRep@@QEAAX_K@Z
                       0x17c0  300  ?__autoclassinit2@CHKR_CommunicationHkrmqReq@@QEAAX_K@Z
                       0x17c0  301  ?__autoclassinit2@CHKR_CommunicationHkrmqSub@@QEAAX_K@Z
                       0x17c0  302  ?__autoclassinit2@CHKR_CommunicationNanomsg@@QEAAX_K@Z
                       0x17c0  303  ?__autoclassinit2@CHKR_CommunicationNanomsgBus@@QEAAX_K@Z
                       0x17c0  304  ?__autoclassinit2@CHKR_CommunicationNanomsgPair@@QEAAX_K@Z
                       0x17c0  305  ?__autoclassinit2@CHKR_CommunicationNanomsgPub@@QEAAX_K@Z
                       0x17c0  306  ?__autoclassinit2@CHKR_CommunicationNanomsgRep@@QEAAX_K@Z
                       0x17c0  307  ?__autoclassinit2@CHKR_CommunicationNanomsgReq@@QEAAX_K@Z
                       0x17c0  308  ?__autoclassinit2@CHKR_CommunicationNanomsgRespondent@@QEAAX_K@Z
                       0x17c0  309  ?__autoclassinit2@CHKR_CommunicationNanomsgSub@@QEAAX_K@Z
                       0x17c0  310  ?__autoclassinit2@CHKR_CommunicationNanomsgSurveyor@@QEAAX_K@Z
                       0x17c0  311  ?__autoclassinit2@CHKR_CommunicationPCIEMq@@QEAAX_K@Z
                       0x17c0  312  ?__autoclassinit2@CHKR_CommunicationPCIEMqPairC@@QEAAX_K@Z
                       0x17c0  313  ?__autoclassinit2@CHKR_CommunicationPCIEMqPairS@@QEAAX_K@Z
                       0x17c0  314  ?__autoclassinit2@CHKR_CommunicationPCIEMqPub@@QEAAX_K@Z
                       0x17c0  315  ?__autoclassinit2@CHKR_CommunicationPCIEMqRep@@QEAAX_K@Z
                       0x17c0  316  ?__autoclassinit2@CHKR_CommunicationPCIEMqReq@@QEAAX_K@Z
                       0x17c0  317  ?__autoclassinit2@CHKR_CommunicationPCIEMqSub@@QEAAX_K@Z
                       0x17c0  318  ?__autoclassinit2@CHKR_CommunicationZeromq@@QEAAX_K@Z
                       0x17c0  319  ?__autoclassinit2@CHKR_CommunicationZeromqDealer@@QEAAX_K@Z
                       0x17c0  320  ?__autoclassinit2@CHKR_CommunicationZeromqPair@@QEAAX_K@Z
                       0x17c0  321  ?__autoclassinit2@CHKR_CommunicationZeromqPub@@QEAAX_K@Z
                       0x17c0  322  ?__autoclassinit2@CHKR_CommunicationZeromqPull@@QEAAX_K@Z
                       0x17c0  323  ?__autoclassinit2@CHKR_CommunicationZeromqPush@@QEAAX_K@Z
                       0x17c0  324  ?__autoclassinit2@CHKR_CommunicationZeromqRep@@QEAAX_K@Z
                       0x17c0  325  ?__autoclassinit2@CHKR_CommunicationZeromqReq@@QEAAX_K@Z
                       0x17c0  326  ?__autoclassinit2@CHKR_CommunicationZeromqRouter@@QEAAX_K@Z
                       0x17c0  327  ?__autoclassinit2@CHKR_CommunicationZeromqStream@@QEAAX_K@Z
                       0x17c0  328  ?__autoclassinit2@CHKR_CommunicationZeromqSub@@QEAAX_K@Z
                       0x17c0  329  ?__autoclassinit2@CHKR_CommunicationZeromqXPub@@QEAAX_K@Z
                       0x17c0  330  ?__autoclassinit2@CHKR_CommunicationZeromqXSub@@QEAAX_K@Z
                       0x17c0  331  ?__autoclassinit2@CHKR_FactoryCommunicationZeromq@@QEAAX_K@Z */
  memset(this,0,param_1);
  return;
}

